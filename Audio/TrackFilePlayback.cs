using System.IO;
using NAudio.Wave;

namespace ABPlayerSuite.Audio;

/// <summary>Single-file playback via NAudio (NuGet). Stops any prior output before starting a new path.</summary>
public static class TrackFilePlayback
{
    private static readonly object Sync = new();
    private static WaveOutEvent? _output;
    private static IDisposable? _reader;

    public static void Play(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        var full = Path.GetFullPath(path);
        if (!File.Exists(full))
            return;

        lock (Sync)
        {
            StopInternal();

            IWaveProvider wave;
            try
            {
                var r = new AudioFileReader(full);
                _reader = r;
                wave = r;
            }
            catch
            {
                var r = new MediaFoundationReader(full);
                _reader = r;
                wave = r;
            }

            var outDev = new WaveOutEvent();
            _output = outDev;
            outDev.PlaybackStopped += OnPlaybackStopped;
            outDev.Init(wave);
            outDev.Play();
        }
    }

    public static void Stop()
    {
        lock (Sync)
            StopInternal();
    }

    private static void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        lock (Sync)
        {
            if (sender is not WaveOutEvent w || !ReferenceEquals(w, _output))
                return;

            StopInternal();
        }
    }

    private static void StopInternal()
    {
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
                if (_output.PlaybackState == PlaybackState.Playing)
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
    }
}
