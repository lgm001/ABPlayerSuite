using System.Collections.Generic;
using System.IO;
using System.Linq;
using ABPlayerSuite.Models;
using ATL;
using PictureInfo = ATL.PictureInfo;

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

                var (coverBytes, coverMime) = CopyEmbeddedCover(track);
                book.Files.Add(new BookFile
                {
                    FilePath = file,
                    Title = track.Title,
                    Album = track.Album,
                    Artist = track.Artist,
                    TrackNumber = track.TrackNumber > 0 ? track.TrackNumber : null,
                    TrackTotal = track.TrackTotal > 0 ? track.TrackTotal : null,
                    Duration = duration,
                    CoverImage = coverBytes,
                    CoverMimeType = coverMime,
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

    /// <summary>
    /// Prefer front-cover art, then any picture with payload. Accessing <see cref="Track.EmbeddedPictures"/>
    /// triggers ATL lazy-load of picture binaries (library calls <c>Update(true)</c> internally).
    /// </summary>
    private static (byte[]? Bytes, string? Mime) CopyEmbeddedCover(Track track)
    {
        static PictureInfo? PickPicture(IList<PictureInfo> pics)
        {
            foreach (var p in pics)
            {
                if (p.PictureData is { Length: > 0 } && p.PicType == PictureInfo.PIC_TYPE.Front)
                    return p;
            }

            foreach (var p in pics)
            {
                if (p.PictureData is { Length: > 0 } && p.PicType == PictureInfo.PIC_TYPE.Generic)
                    return p;
            }

            foreach (var p in pics)
            {
                if (p.PictureData is { Length: > 0 })
                    return p;
            }

            return null;
        }

        var pics = track.EmbeddedPictures;
        if (pics is not { Count: > 0 })
            return (null, null);

        var pic = PickPicture(pics) ?? pics.FirstOrDefault(p => p.PictureData is { Length: > 0 });
        if (pic?.PictureData is not { Length: > 0 } bytes)
            return (null, null);

        var copy = new byte[bytes.Length];
        Buffer.BlockCopy(bytes, 0, copy, 0, bytes.Length);
        var mime = string.IsNullOrWhiteSpace(pic.MimeType) ? null : pic.MimeType.Trim();
        return (copy, mime);
    }

    private static bool IsAudio(string path)
    {
        var ext = Path.GetExtension(path).ToLowerInvariant();
        return ext is ".mp3" or ".m4a" or ".m4b" or ".flac" or ".ogg";
    }
}
