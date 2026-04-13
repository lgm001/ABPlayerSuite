namespace ABPlayerSuite.Models;

/// <summary>One audio file and tags read via ATL (<see cref="ATL.Track"/>).</summary>
public class BookFile
{
    public string? FilePath { get; set; }
    public string? Title { get; set; }
    public string? Album { get; set; }
    public string? Artist { get; set; }
    public int? TrackNumber { get; set; }
    public int? TrackTotal { get; set; }
    public TimeSpan? Duration { get; set; }

    /// <summary>First usable embedded cover from tags (JPEG/PNG/etc. raw bytes), if any.</summary>
    public byte[]? CoverImage { get; set; }
}
