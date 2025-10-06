using DJPM.Core.Models;

namespace DJPM.Core.Services.Abstractions;

public interface IMetadataService
{
    Task<TrackEntry?> ReadAudioMetadataAsync(string filePath, CancellationToken ct);
}


