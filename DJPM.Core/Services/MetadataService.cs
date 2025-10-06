using DJPM.Core.Models;
using DJPM.Core.Services.Abstractions;
using TagLib;

namespace DJPM.Core.Services;

public sealed class MetadataService : IMetadataService
{
    public Task<TrackEntry?> ReadAudioMetadataAsync(string filePath, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
        {
            return Task.FromResult<TrackEntry?>(null);
        }

        try
        {
            using var file = TagLib.File.Create(filePath);
            var title = string.IsNullOrWhiteSpace(file.Tag.Title) ? Path.GetFileNameWithoutExtension(filePath) : file.Tag.Title!;
            var artist = file.Tag.FirstPerformer ?? string.Empty;
            var duration = file.Properties.Duration;

            double? bpm = null;
            if (file.Tag.BeatsPerMinute > 0)
            {
                bpm = file.Tag.BeatsPerMinute;
            }

            string? key = null;
            if (!string.IsNullOrWhiteSpace(file.Tag.InitialKey))
            {
                key = file.Tag.InitialKey;
            }

            var track = new TrackEntry
            {
                Title = title,
                Artist = artist,
                Duration = duration,
                Bpm = bpm,
                MusicalKey = key,
                FilePath = filePath,
            };
            return Task.FromResult<TrackEntry?>(track);
        }
        catch
        {
            return Task.FromResult<TrackEntry?>(null);
        }
    }
}


