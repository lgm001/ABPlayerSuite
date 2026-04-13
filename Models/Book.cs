namespace ABPlayerSuite.Models;

/// <summary>Semantic book unit: unified <see cref="BookMetadata"/> plus ordered <see cref="BookFile"/> members.</summary>
public class Book
{
    public BookMetadata Metadata { get; set; } = new();
    public List<BookFile> Files { get; set; } = new();
}
