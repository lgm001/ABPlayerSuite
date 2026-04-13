using System.Collections.Generic;
using System.IO;
using System.Linq;
using ABPlayerSuite.Models;

namespace ABPlayerSuite.Library;

/// <summary>
/// Scans a single folder for audio files, extracts per-file metadata (placeholder until AtomicPaisley MP4/M4B),
/// and builds one <see cref="T:ABPlayerSuite.Models.Book"/> cluster (dominant album, aggregated duration, files attached).
/// </summary>
public sealed class BookScan
{
    private static readonly HashSet<string> AudioExtensions =
    [
        ".mp3", ".m4a", ".m4b", ".flac", ".ogg",
    ];

    public string FolderPath { get; }

    public List<BookFile> Files { get; } = new();

    public Book? Result { get; private set; }

    public BookScan(string folderPath) =>
        FolderPath = string.IsNullOrWhiteSpace(folderPath)
            ? throw new ArgumentException("Folder path is required.", nameof(folderPath))
            : Path.GetFullPath(folderPath);

    public void Scan()
    {
        Files.Clear();
        Result = null;

        if (!Directory.Exists(FolderPath))
        {
            Result = new Book();
            return;
        }

        var audioPaths = Directory
            .EnumerateFiles(FolderPath, "*.*", SearchOption.TopDirectoryOnly)
            .Where(IsAudio)
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase);

        foreach (var path in audioPaths)
            Files.Add(ExtractMetadata(path));

        Result = BuildBook();
    }

    private static bool IsAudio(string path)
    {
        var ext = Path.GetExtension(path);
        return !string.IsNullOrEmpty(ext) && AudioExtensions.Contains(ext.ToLowerInvariant());
    }

    /// <summary>Placeholder: replace with AtomicPaisley MP4 reader / format-specific tag extraction.</summary>
    private static BookFile ExtractMetadata(string filePath) =>
        new()
        {
            FilePath = filePath,
            Title = "Unknown",
            Album = "Unknown",
            Author = "Unknown",
            Narrator = null,
        };

    private Book BuildBook()
    {
        var book = new Book();
        book.Files.AddRange(Files);

        if (Files.Count == 0)
            return book;

        var dominantAlbum = Files
            .Where(f => !string.IsNullOrWhiteSpace(f.Album))
            .GroupBy(f => f.Album!, StringComparer.Ordinal)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.Key)
            .FirstOrDefault();

        var primary = (!string.IsNullOrEmpty(dominantAlbum)
                ? Files.FirstOrDefault(f => string.Equals(f.Album, dominantAlbum, StringComparison.Ordinal))
                : null)
            ?? Files[0];

        book.Metadata.Title = !string.IsNullOrWhiteSpace(primary.Album)
            ? primary.Album
            : primary.Title;
        book.Metadata.Author = primary.Author;
        book.Metadata.Narrator = primary.Narrator;
        book.Metadata.MediaType = Path.GetExtension(primary.FilePath ?? "").TrimStart('.').ToLowerInvariant();

        var totalSeconds = Files.Sum(f => f.Duration?.TotalSeconds ?? 0d);
        book.Metadata.Duration = totalSeconds > 0 ? TimeSpan.FromSeconds(totalSeconds) : null;

        book.Metadata.CoverImage = Files
            .Select(f => f.CoverImage)
            .FirstOrDefault(b => b is { Length: > 0 });

        book.Metadata.FilePath = primary.FilePath;

        return book;
    }
}
