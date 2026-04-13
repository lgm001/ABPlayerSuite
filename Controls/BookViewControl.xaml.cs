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

    private static string? NormalizeCoverMime(string? mimeType)
    {
        if (string.IsNullOrWhiteSpace(mimeType))
            return null;
        var m = mimeType.Trim().ToLowerInvariant();
        return m switch
        {
            "jpg" or "jpeg" => "image/jpeg",
            "png" => "image/png",
            "gif" => "image/gif",
            "bmp" => "image/bmp",
            "tif" or "tiff" => "image/tiff",
            "webp" => "image/webp",
            _ => m
        };
    }

    private static ImageSource DecodeCoverBytes(byte[] bytes, string? mimeType)
    {
        var mime = NormalizeCoverMime(mimeType);
        if (!string.IsNullOrEmpty(mime))
        {
            try
            {
                using var stream = new MemoryStream(bytes, writable: false);
                BitmapDecoder? decoder = mime switch
                {
                    "image/jpeg" or "image/jpg" or "image/pjpeg" => new JpegBitmapDecoder(
                        stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad),
                    "image/png" => new PngBitmapDecoder(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad),
                    "image/gif" => new GifBitmapDecoder(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad),
                    "image/bmp" or "image/x-ms-bmp" or "image/x-windows-bmp" => new BmpBitmapDecoder(
                        stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad),
                    "image/tiff" or "image/tif" => new TiffBitmapDecoder(
                        stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad),
                    _ => null
                };
                if (decoder is not null)
                {
                    var frame = decoder.Frames[0];
                    frame.Freeze();
                    return frame;
                }
            }
            catch
            {
                // Fall through to sniffing / BitmapImage.
            }
        }

        try
        {
            using var stream = new MemoryStream(bytes, writable: false);
            var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
            var frame = decoder.Frames[0];
            frame.Freeze();
            return frame;
        }
        catch
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = new MemoryStream(bytes);
            image.EndInit();
            image.Freeze();
            return image;
        }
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
            CoverArtImage.Source = DecodeCoverBytes(bytes, Book?.CoverMimeType);
        }
        catch
        {
            CoverArtImage.Source = LoadFallbackBookPackImage();
        }
    }
}
