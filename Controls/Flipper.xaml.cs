using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ABPlayerSuite.Controls;

/// <summary>
/// Circular, image-based “card flip” illusion via horizontal scale (1 → 0 → −1 → 0 → 1), GPU-friendly.
/// </summary>
public partial class Flipper : UserControl
{
    private Storyboard? _flipStoryboard;

    public Flipper()
    {
        InitializeComponent();
        Loaded += (_, _) => _flipStoryboard ??= (Storyboard)Resources["FlipStoryboard"];
    }

    public ImageSource? Source
    {
        get => (ImageSource?)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly DependencyProperty SourceProperty =
        DependencyProperty.Register(
            nameof(Source),
            typeof(ImageSource),
            typeof(Flipper),
            new PropertyMetadata(null, OnSourceChanged));

    /// <summary>When true, runs the flip cycle on a loop until set false.</summary>
    public bool IsFlipping
    {
        get => (bool)GetValue(IsFlippingProperty);
        set => SetValue(IsFlippingProperty, value);
    }

    public static readonly DependencyProperty IsFlippingProperty =
        DependencyProperty.Register(
            nameof(IsFlipping),
            typeof(bool),
            typeof(Flipper),
            new PropertyMetadata(false, OnIsFlippingChanged));

    private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var c = (Flipper)d;
        c.FlipImage.Source = (ImageSource?)e.NewValue;
    }

    private static void OnIsFlippingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var c = (Flipper)d;
        var sb = c._flipStoryboard ?? (Storyboard)c.Resources["FlipStoryboard"];
        c._flipStoryboard = sb;

        if ((bool)e.NewValue)
            sb.Begin(c, true);
        else
        {
            sb.Stop(c);
            c.FlipScale.ScaleX = 1;
            c.FlipScale.ScaleY = 1;
        }
    }

    private void Root_OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (ActualWidth <= 0 || ActualHeight <= 0)
            return;

        var cx = ActualWidth * 0.5;
        var cy = ActualHeight * 0.5;
        var r = System.Math.Min(ActualWidth, ActualHeight) * 0.5;
        ClipHost.Clip = new EllipseGeometry(new System.Windows.Point(cx, cy), r, r);
    }
}
