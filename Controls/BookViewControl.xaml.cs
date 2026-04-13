using System.Windows;
using System.Windows.Controls;
using ABPlayerSuite.Models;

namespace ABPlayerSuite.Controls;

public partial class BookViewControl : UserControl
{
    public static readonly DependencyProperty BookProperty = DependencyProperty.Register(
        nameof(Book),
        typeof(BookMetadata),
        typeof(BookViewControl),
        new PropertyMetadata(null));

    public BookMetadata? Book
    {
        get => (BookMetadata?)GetValue(BookProperty);
        set => SetValue(BookProperty, value);
    }

    public BookViewControl() => InitializeComponent();
}
