using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
using DJPM.Core.Models;
using DJPM.Core.Repositories;
using DJPM.Core.Services.Abstractions;
using DJPM.Core.Utils;

namespace DJPM.Core.Repositories;

public sealed class JsonSetListRepository : ISetListRepository
{
    private readonly IFileService _fileService;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly ConcurrentDictionary<Guid, SetList> _cache = new();

    public JsonSetListRepository(IFileService fileService)
    {
        _fileService = fileService;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };
    }

    public async Task<IReadOnlyList<SetList>> GetAllAsync(CancellationToken ct)
    {
        var root = await _fileService.EnsureRootFolderAsync(ct);
        var files = Directory.EnumerateFiles(root, "*.json", SearchOption.TopDirectoryOnly);
        var results = new List<SetList>();
        foreach (var f in files)
        {
            var text = await _fileService.ReadTextAsync(f, ct);
            var item = JsonSerializer.Deserialize<SetList>(text, _jsonOptions);
            if (item is null) continue;
            _cache[item.Id] = item;
            results.Add(item);
        }
        return results;
    }

    public Task<SetList?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        _cache.TryGetValue(id, out var value);
        return Task.FromResult(value);
    }

    public async Task<SetList> SaveAsync(SetList setList, CancellationToken ct)
    {
        setList.SchemaVersion = SetList.CurrentSchemaVersion;
        setList.UpdatedAt = DateTimeOffset.UtcNow;
        setList.Slug = SlugHelper.Slugify(setList.Name);

        var root = await _fileService.EnsureRootFolderAsync(ct);
        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss");
        var fileName = $"{setList.Slug}_{timestamp}.json";
        var fullPath = Path.Combine(root, fileName);

        // Backup previous versions if a file with same slug exists
        var existing = Directory.EnumerateFiles(root, $"{setList.Slug}_*.json").OrderByDescending(p => p).FirstOrDefault();
        if (existing is not null)
        {
            var backups = await _fileService.EnsureBackupsFolderAsync(ct);
            var backupName = Path.GetFileNameWithoutExtension(existing) + $"_bk_{timestamp}.json";
            var backupPath = Path.Combine(backups, backupName);
            var existingText = await _fileService.ReadTextAsync(existing, ct);
            await _fileService.WriteTextAsync(backupPath, existingText, ct);
        }

        var json = JsonSerializer.Serialize(setList, _jsonOptions);
        await _fileService.WriteTextAsync(fullPath, json, ct);
        _cache[setList.Id] = setList;
        return setList;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var root = await _fileService.EnsureRootFolderAsync(ct);
        var match = Directory.EnumerateFiles(root, "*.json").FirstOrDefault(f =>
        {
            try
            {
                var text = File.ReadAllText(f);
                var obj = JsonSerializer.Deserialize<SetList>(text, _jsonOptions);
                return obj?.Id == id;
            }
            catch
            {
                return false;
            }
        });

        if (match is null) return false;
        await _fileService.DeleteFileAsync(match, ct);
        _cache.TryRemove(id, out _);
        return true;
    }
}


