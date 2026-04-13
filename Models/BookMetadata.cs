namespace ABPlayerSuite.Models;

public class BookMetadata
{
    // --- Identity ---
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? Series { get; set; }
    public int? SeriesIndex { get; set; }
    public string? Author { get; set; }
    public string? Narrator { get; set; }
    public string? Publisher { get; set; }
    public int? PublicationYear { get; set; }
    public string? Language { get; set; }
    public string? Isbn { get; set; }

    // --- Classification ---
    public List<string> Genres { get; set; } = new();
    public List<string> Keywords { get; set; } = new();
    public string? Edition { get; set; }
    public string? Copyright { get; set; }

    // --- Structure ---
    public TimeSpan? Duration { get; set; }
    public int? TotalChapters { get; set; }

    // --- Audiobook Media Mapping ---
    public int TrackNumber { get; set; }
    public int TrackTotal { get; set; }
    public int DiscNumber { get; set; }
    public int DiscTotal { get; set; }

    // --- Artwork ---
    public byte[]? CoverImage { get; set; }

    // --- File Info ---
    public string? MediaType { get; set; }
    public string? FilePath { get; set; }

    // --- Custom Tags (for formats that support them) ---
    public Dictionary<string, string> Custom { get; set; } = new();
}
