namespace ABPlayerSuite.Models;

/// <summary>Clustered album + member files (from <see cref="Library.BookScan"/>).</summary>
public class Book
{
    public string? Album { get; set; }
    public List<BookFile> Files { get; set; } = new();
}
