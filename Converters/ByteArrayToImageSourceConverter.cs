using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ABPlayerSuite.Converters;

/// <summary>
/// Decodes in-memory cover bytes into a frozen <see cref="BitmapImage"/>.
/// Uses <see cref="BitmapCacheOption.OnLoad"/> so no stream is held after decode (no file paths are opened here).
/// When there is no cover, returns the embedded <c>Assets/Images/books.png</c> (pack URI, not a user file handle).
/// </summary>
public sealed class ByteArrayToImageSourceConverter : IValueConverter
{
    private static readonly object PlaceholderLock = new();
    private static ImageSource? _placeholder;

    private static ImageSource GetPlaceholder()
    {
        lock (PlaceholderLock)
        {
            if (_placeholder != null)
                return _placeholder;

            var name = Assembly.GetExecutingAssembly().GetName().Name ?? "ABPlayerSuite";
            var uri = new Uri($"pack://application:,,,/{name};component/Assets/Images/books.png", UriKind.Absolute);
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = uri;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            _placeholder = image;
            return image;
        }
    }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not byte[] bytes || bytes.Length == 0)
            return GetPlaceholder();

        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.StreamSource = new MemoryStream(bytes);
        image.EndInit();
        image.Freeze();
        return image;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
