using ABPlayerSuite.Annotations;

namespace ABPlayerSuite.Models;

public class BookMetadata
{
    // --- Identity (tag-mapped) ---
    [TagMap("©nam", "Title")]
    public string? Title { get; set; }

    [TagMap("©ART", "Author / Artist")]
    public string? Author { get; set; }

    [TagMap("aART", "Album Artist (Author)")]
    public string? AlbumArtist { get; set; }

    [TagMap("----:com.apple.iTunes:NARRATOR", "Narrator")]
    public string? Narrator { get; set; }

    [TagMap("©alb", "Album (Book Title)")]
    public string? Album { get; set; }

    [TagMap("----:com.apple.iTunes:SERIES", "Series Name")]
    public string? Series { get; set; }

    [TagMap("----:com.apple.iTunes:SERIES_INDEX", "Series Index")]
    public int? SeriesIndex { get; set; }

    [TagMap("©day", "Publication Year")]
    public int? Year { get; set; }

    [TagMap("----:com.apple.iTunes:ISBN", "ISBN")]
    public string? Isbn { get; set; }

    [TagMap("©gen", "Genre")]
    public string? Genre { get; set; }

    // --- Identity (other) ---
    public string? Subtitle { get; set; }
    public string? Publisher { get; set; }
    public string? Language { get; set; }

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

    /// <summary>MIME type for <see cref="CoverImage"/> (from embedded tag), e.g. <c>image/jpeg</c>.</summary>
    public string? CoverMimeType { get; set; }

    // --- File Info ---
    public string? MediaType { get; set; }
    public string? FilePath { get; set; }

    // --- Custom Tags (for formats that support them) ---
    public Dictionary<string, string> Custom { get; set; } = new();
}
