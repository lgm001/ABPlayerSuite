using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using NAudio.Wave;

namespace ABPlayerSuite.Audio;

/// <summary>Central playback instance (NAudio). UI binds here; tiles call <see cref="LoadAndPlay"/>.</summary>
public sealed class MediaPlaybackService : INotifyPropertyChanged
{
    private const string IdleTitle = "No chapter loaded";
    private const string IdleSubtitle = "Select a book from the library";

    private readonly DispatcherTimer _positionTimer;
    private readonly object _sync = new();

    private WaveOutEvent? _output;
    private WaveStream? _reader;
    private string? _lastPath;
    private string? _lastTitle;
    private string? _lastSubtitle;
    private bool _scrubbing;

    private string _nowPlayingTitle = IdleTitle;
    private string _nowPlayingSubtitle = IdleSubtitle;
    private string _currentTimeDisplay = "0:00";
    private string _remainingTimeDisplay = "0:00";
    private double _transportPositionNormalized;
    private bool _isPlaying;

    public event PropertyChangedEventHandler? PropertyChanged;

    public MediaPlaybackService()
    {
        _positionTimer = new DispatcherTimer(DispatcherPriority.Normal, Dispatcher.CurrentDispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(300),
        };
        _positionTimer.Tick += (_, _) => OnPositionTick();
    }

    public string NowPlayingTitle
    {
        get => _nowPlayingTitle;
        private set => SetField(ref _nowPlayingTitle, value);
    }

    public string NowPlayingSubtitle
    {
        get => _nowPlayingSubtitle;
        private set => SetField(ref _nowPlayingSubtitle, value);
    }

    /// <summary>0–1 transport position for the slider (read-only while playing unless scrubbing).</summary>
    public double TransportPositionNormalized
    {
        get => _transportPositionNormalized;
        private set => SetField(ref _transportPositionNormalized, value);
    }

    public bool IsPlaying
    {
        get => _isPlaying;
        private set => SetField(ref _isPlaying, value);
    }

    /// <summary>Elapsed position (H:MM:SS or M:SS).</summary>
    public string CurrentTimeDisplay
    {
        get => _currentTimeDisplay;
        private set => SetField(ref _currentTimeDisplay, value);
    }

    /// <summary>Time remaining in the current file (same format as <see cref="CurrentTimeDisplay"/>).</summary>
    public string RemainingTimeDisplay
    {
        get => _remainingTimeDisplay;
        private set => SetField(ref _remainingTimeDisplay, value);
    }

    public bool HasActiveOutput => _output != null;

    public void LoadAndPlay(string? filePath, string? title, string? subtitle)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        var full = Path.GetFullPath(filePath);
        if (!File.Exists(full))
            return;

        lock (_sync)
        {
            StopInternal(updateUi: false);

            WaveStream stream;
            try
            {
                stream = new AudioFileReader(full);
            }
            catch
            {
                stream = new MediaFoundationReader(full);
            }

            _reader = stream;
            _lastPath = full;
            _lastTitle = title;
            _lastSubtitle = subtitle;

            var outDev = new WaveOutEvent();
            _output = outDev;
            outDev.PlaybackStopped += OnPlaybackStopped;
            outDev.Init(stream);
            outDev.Play();

            NowPlayingTitle = string.IsNullOrWhiteSpace(title) ? Path.GetFileNameWithoutExtension(full) : title!;
            NowPlayingSubtitle = string.IsNullOrWhiteSpace(subtitle) ? Path.GetDirectoryName(full) ?? IdleSubtitle : subtitle!;
            IsPlaying = true;
            TransportPositionNormalized = 0;
            RefreshTimeDisplays();
            _positionTimer.Start();
            Raise(nameof(HasActiveOutput));
        }
    }

    public void TogglePlayPause()
    {
        lock (_sync)
        {
            if (_output is null)
            {
                if (!string.IsNullOrWhiteSpace(_lastPath))
                    LoadAndPlay(_lastPath, _lastTitle, _lastSubtitle);
                return;
            }

            if (_output.PlaybackState == PlaybackState.Playing)
            {
                _output.Pause();
                IsPlaying = false;
                _positionTimer.Stop();
                RefreshTimeDisplays();
            }
            else if (_output.PlaybackState == PlaybackState.Paused)
            {
                _output.Play();
                IsPlaying = true;
                _positionTimer.Start();
                RefreshTimeDisplays();
            }
        }
    }

    public void BeginScrub() => _scrubbing = true;

    public void EndScrubAndCommit(double normalized)
    {
        _scrubbing = false;
        SeekToNormalized(normalized);
    }

    public void SeekToNormalized(double normalized)
    {
        lock (_sync)
        {
            if (_reader is null)
                return;

            var total = _reader.TotalTime;
            if (total <= TimeSpan.Zero)
                return;

            var clamped = Math.Clamp(normalized, 0d, 1d);
            _reader.CurrentTime = TimeSpan.FromTicks((long)(total.Ticks * clamped));
            TransportPositionNormalized = clamped;
            RefreshTimeDisplays();
        }
    }

    public void Stop()
    {
        lock (_sync)
            StopInternal(updateUi: true);
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        lock (_sync)
        {
            if (sender is not WaveOutEvent w || !ReferenceEquals(w, _output))
                return;

            StopInternal(updateUi: true);
        }
    }

    private void OnPositionTick()
    {
        lock (_sync)
        {
            if (_scrubbing || _reader is null || _output?.PlaybackState != PlaybackState.Playing)
                return;

            var total = _reader.TotalTime;
            if (total <= TimeSpan.Zero)
                return;

            var pos = _reader.CurrentTime;
            TransportPositionNormalized = pos.TotalSeconds / total.TotalSeconds;
            RefreshTimeDisplays();
        }
    }

    private void StopInternal(bool updateUi)
    {
        _positionTimer.Stop();

        if (_output != null)
        {
            try
            {
                _output.PlaybackStopped -= OnPlaybackStopped;
            }
            catch
            {
                // ignore
            }

            try
            {
                if (_output.PlaybackState == PlaybackState.Playing || _output.PlaybackState == PlaybackState.Paused)
                    _output.Stop();
            }
            catch
            {
                // ignore
            }

            try
            {
                _output.Dispose();
            }
            catch
            {
                // ignore
            }

            _output = null;
        }

        try
        {
            _reader?.Dispose();
        }
        catch
        {
            // ignore
        }

        _reader = null;
        IsPlaying = false;
        TransportPositionNormalized = 0;
        RefreshTimeDisplays();
        Raise(nameof(HasActiveOutput));

        if (updateUi)
        {
            NowPlayingTitle = IdleTitle;
            NowPlayingSubtitle = IdleSubtitle;
        }
    }

    private void RefreshTimeDisplays()
    {
        if (_reader is null)
        {
            CurrentTimeDisplay = "0:00";
            RemainingTimeDisplay = "0:00";
            return;
        }

        var total = _reader.TotalTime;
        var pos = _reader.CurrentTime;
        var rem = total - pos;
        if (rem < TimeSpan.Zero)
            rem = TimeSpan.Zero;

        CurrentTimeDisplay = FormatTrackHms(pos);
        RemainingTimeDisplay = FormatTrackHms(rem);
    }

    private static string FormatTrackHms(TimeSpan ts)
    {
        if (ts < TimeSpan.Zero)
            ts = TimeSpan.Zero;

        var h = (int)ts.TotalHours;
        if (h > 0)
            return $"{h}:{ts.Minutes:D2}:{ts.Seconds:D2}";

        var m = (int)ts.TotalMinutes;
        return $"{m}:{ts.Seconds:D2}";
    }

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
            return;
        field = value;
        Raise(propertyName);
    }

    private void Raise([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
