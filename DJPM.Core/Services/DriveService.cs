using DJPM.Core.Services.Abstractions;

namespace DJPM.Core.Services;

public sealed class DriveService : IDriveService
{
    public Task<IReadOnlyList<RemovableDrive>> GetRemovableDrivesAsync(CancellationToken ct)
    {
        var drives = DriveInfo.GetDrives()
            .Where(d => d.DriveType == DriveType.Removable || d.DriveType == DriveType.CDRom)
            .Select(d => new RemovableDrive(
                Name: d.Name.TrimEnd('\\', '/'),
                RootPath: d.RootDirectory.FullName,
                TotalSizeBytes: d.IsReady ? d.TotalSize : null))
            .ToList();
        return Task.FromResult<IReadOnlyList<RemovableDrive>>(drives);
    }
}


