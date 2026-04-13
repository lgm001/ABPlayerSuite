using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ABPlayerSuite.Audio;
using FontAwesome.Sharp;

namespace ABPlayerSuite.Player;

public partial class PlayerTransportBar : UserControl
{
    private MediaPlaybackService? _playback;
    private bool _sliderScrubActive;

    public PlayerTransportBar()
    {
        InitializeComponent();
    }

    private void PlayerTransportBar_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (Application.Current is not App app)
            return;

        if (_playback != null)
            _playback.PropertyChanged -= OnPlaybackPropertyChanged;

        _playback = app.MediaPlayback;
        DataContext = _playback;
        _playback.PropertyChanged += OnPlaybackPropertyChanged;
        SyncPlayIcon(_playback.IsPlaying);
        PositionSlider.Value = _playback.TransportPositionNormalized;
    }

    private void OnPlaybackPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_playback is null || sender is not MediaPlaybackService svc)
            return;

        if (e.PropertyName == nameof(MediaPlaybackService.IsPlaying))
            SyncPlayIcon(svc.IsPlaying);

        if (e.PropertyName == nameof(MediaPlaybackService.TransportPositionNormalized) && !_sliderScrubActive)
            PositionSlider.Value = svc.TransportPositionNormalized;
    }

    private void SyncPlayIcon(bool isPlaying) =>
        BtnPlayIcon.Icon = isPlaying ? IconChar.Pause : IconChar.Play;

    private void TransportPlayPause_Click(object sender, RoutedEventArgs e)
    {
        if (Application.Current is App app)
            app.MediaPlayback.TogglePlayPause();
    }

    private void PositionSlider_OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (Application.Current is not App app)
            return;
        _sliderScrubActive = true;
        app.MediaPlayback.BeginScrub();
    }

    private void PositionSlider_OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (Application.Current is not App app)
            return;
        if (!_sliderScrubActive)
            return;
        _sliderScrubActive = false;
        app.MediaPlayback.EndScrubAndCommit(PositionSlider.Value);
    }

    private void PositionSlider_OnLostMouseCapture(object sender, MouseEventArgs e)
    {
        if (Application.Current is not App app)
            return;
        if (!_sliderScrubActive)
            return;
        _sliderScrubActive = false;
        app.MediaPlayback.EndScrubAndCommit(PositionSlider.Value);
    }

    private void PlaceholderTransport_Click(object sender, RoutedEventArgs e)
    {
        // Reserved: prev / next / seek steps, etc.
    }
}
