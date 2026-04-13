using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ABPlayerSuite.Models;

namespace ABPlayerSuite.Controls;

public partial class BookViewControl : UserControl
{
    private static readonly object PlaceholderLock = new();
    private static BitmapImage? _fallbackBookPackImage;

    public static readonly DependencyProperty BookProperty = DependencyProperty.Register(
        nameof(Book),
        typeof(BookMetadata),
        typeof(BookViewControl),
        new PropertyMetadata(null, OnBookChanged));

    public BookMetadata? Book
    {
        get => (BookMetadata?)GetValue(BookProperty);
        set => SetValue(BookProperty, value);
    }

    public BookViewControl()
    {
        InitializeComponent();
        Loaded += (_, _) => ApplyCoverSource();
    }

    private void CardRoot_MouseEnter(object sender, MouseEventArgs e) =>
        HoverOverlayGrid.Visibility = Visibility.Visible;

    private void CardRoot_MouseLeave(object sender, MouseEventArgs e) =>
        HoverOverlayGrid.Visibility = Visibility.Collapsed;

    private void PlayHover_Click(object sender, RoutedEventArgs e)
    {
        if (Application.Current is App app)
            app.MediaPlayback.LoadAndPlay(Book?.FilePath, Book?.Title, Book?.Album ?? Book?.Subtitle);
        e.Handled = true;
    }

    private static void OnBookChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((BookViewControl)d).ApplyCoverSource();

    /// <summary>Embedded <c>Assets/Images/book.png</c> (pack URI, OnLoad — not a user file lock).</summary>
    private static BitmapImage LoadFallbackBookPackImage()
    {
        lock (PlaceholderLock)
        {
            if (_fallbackBookPackImage != null)
                return _fallbackBookPackImage;

            var name = Assembly.GetExecutingAssembly().GetName().Name ?? "ABPlayerSuite";
            var uri = new Uri($"pack://application:,,,/{name};component/Assets/Images/book.png", UriKind.Absolute);
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = uri;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            _fallbackBookPackImage = image;
            return image;
        }
    }

    private static ImageSource DecodeCoverBytes(byte[] bytes)
    {
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.StreamSource = new MemoryStream(bytes);
        image.EndInit();
        image.Freeze();
        return image;
    }

    private void ApplyCoverSource()
    {
        if (CoverArtImage is null)
            return;

        var bytes = Book?.CoverImage;
        if (bytes is null || bytes.Length == 0)
        {
            CoverArtImage.Source = LoadFallbackBookPackImage();
            return;
        }

        try
        {
            CoverArtImage.Source = DecodeCoverBytes(bytes);
        }
        catch
        {
            CoverArtImage.Source = LoadFallbackBookPackImage();
        }
    }
}
