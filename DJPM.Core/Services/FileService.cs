using DJPM.Core.Services.Abstractions;

namespace DJPM.Core.Services;

public sealed class FileService : IFileService
{
    private const string DefaultFolderName = "Lukaubeats\\SetLists";

    public string GetDefaultRootFolder()
    {
        var docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        return Path.Combine(docs, DefaultFolderName);
    }

    public async Task<string> EnsureRootFolderAsync(CancellationToken ct)
    {
        var root = GetDefaultRootFolder();
        Directory.CreateDirectory(root);
        await Task.CompletedTask;
        return root;
    }

    public async Task<string> EnsureBackupsFolderAsync(CancellationToken ct)
    {
        var backups = Path.Combine(GetDefaultRootFolder(), "backups");
        Directory.CreateDirectory(backups);
        await Task.CompletedTask;
        return backups;
    }

    public async Task<string> WriteTextAsync(string filePath, string content, CancellationToken ct)
    {
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        await File.WriteAllTextAsync(filePath, content, ct);
        return filePath;
    }

    public Task<string> ReadTextAsync(string filePath, CancellationToken ct)
    {
        return File.ReadAllTextAsync(filePath, ct);
    }

    public Task<bool> FileExistsAsync(string filePath, CancellationToken ct)
    {
        return Task.FromResult(File.Exists(filePath));
    }

    public Task DeleteFileAsync(string filePath, CancellationToken ct)
    {
        if (File.Exists(filePath)) File.Delete(filePath);
        return Task.CompletedTask;
    }
}


