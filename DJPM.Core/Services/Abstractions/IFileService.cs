namespace DJPM.Core.Services.Abstractions;

public interface IFileService
{
    string GetDefaultRootFolder();
    Task<string> EnsureRootFolderAsync(CancellationToken ct);
    Task<string> EnsureBackupsFolderAsync(CancellationToken ct);
    Task<string> WriteTextAsync(string filePath, string content, CancellationToken ct);
    Task<string> ReadTextAsync(string filePath, CancellationToken ct);
    Task<bool> FileExistsAsync(string filePath, CancellationToken ct);
    Task DeleteFileAsync(string filePath, CancellationToken ct);
}


