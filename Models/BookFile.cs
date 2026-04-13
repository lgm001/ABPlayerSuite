namespace ABPlayerSuite.Models;

/// <summary>Per-file audio substrate: one file on disk and tags extracted from it (AtomicPaisley / tag reader later).</summary>
public class BookFile
{
    public string? FilePath { get; set; }
    public string? Title { get; set; }
    public string? Album { get; set; }
    public string? Author { get; set; }
    public string? Narrator { get; set; }
    public int? TrackNumber { get; set; }
    public int? TrackTotal { get; set; }
    public int? DiscNumber { get; set; }
    public int? DiscTotal { get; set; }
    public TimeSpan? Duration { get; set; }
    public byte[]? CoverImage { get; set; }
    public Dictionary<string, string> Custom { get; set; } = new();
}
