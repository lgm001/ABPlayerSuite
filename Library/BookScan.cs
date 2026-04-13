using System.IO;
using System.Linq;
using ABPlayerSuite.Models;
using ATL;

namespace ABPlayerSuite.Library;

/// <summary>
/// Scans a folder tree (all subfolders), reads tags via <see cref="T:ATL.Track"/> from <c>z440.ATL.Core</c> only — no writes.
/// </summary>
public sealed class BookScan
{
    public string FolderPath { get; }

    public Book Result { get; private set; } = new();

    public BookScan(string folderPath) =>
        FolderPath = string.IsNullOrWhiteSpace(folderPath)
            ? throw new ArgumentException("Folder path is required.", nameof(folderPath))
            : Path.GetFullPath(folderPath);

    public void Scan()
    {
        var book = new Book();

        if (!Directory.Exists(FolderPath))
        {
            Result = book;
            return;
        }

        var paths = Directory
            .EnumerateFiles(FolderPath, "*.*", SearchOption.AllDirectories)
            .Where(IsAudio)
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase);

        foreach (var file in paths)
        {
            try
            {
                var track = new Track(file);

                var durationSeconds = track.Duration;
                TimeSpan? duration = durationSeconds > 0
                    ? TimeSpan.FromSeconds(durationSeconds)
                    : null;

                book.Files.Add(new BookFile
                {
                    FilePath = file,
                    Title = track.Title,
                    Album = track.Album,
                    Artist = track.Artist,
                    TrackNumber = track.TrackNumber > 0 ? track.TrackNumber : null,
                    TrackTotal = track.TrackTotal > 0 ? track.TrackTotal : null,
                    Duration = duration,
                });
            }
            catch
            {
                // Skip files ATL cannot open; keep scan deterministic for the rest of the tree.
            }
        }

        book.Album = book.Files
            .Where(f => !string.IsNullOrWhiteSpace(f.Album))
            .GroupBy(f => f.Album!, StringComparer.Ordinal)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.Key)
            .FirstOrDefault();

        Result = book;
    }

    private static bool IsAudio(string path)
    {
        var ext = Path.GetExtension(path).ToLowerInvariant();
        return ext is ".mp3" or ".m4a" or ".m4b" or ".flac" or ".ogg";
    }
}
