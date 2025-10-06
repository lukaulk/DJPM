namespace DJPM.Core.Services.Abstractions;

public sealed record RemovableDrive(string Name, string RootPath, long? TotalSizeBytes);

public interface IDriveService
{
    Task<IReadOnlyList<RemovableDrive>> GetRemovableDrivesAsync(CancellationToken ct);
}


