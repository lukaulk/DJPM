using DJPM.Core.Models;
using DJPM.Core.Repositories;
using DJPM.Core.Services;
using DJPM.Core.Services.Abstractions;

namespace DJPM.Tests;

public class UnitTest1
{
    [Fact]
    public void CreateSetList_HasDefaults()
    {
        var s = new SetList { Name = "Test" };
        Assert.Equal(SetList.CurrentSchemaVersion, s.SchemaVersion);
        Assert.Equal(0, s.TotalCount);
    }

    private sealed class InMemoryFileService : IFileService
    {
        private readonly string _dir = Path.Combine(Path.GetTempPath(), "DJPMTests", Guid.NewGuid().ToString("N"));
        public InMemoryFileService()
        {
            Directory.CreateDirectory(_dir);
        }
        public Task DeleteFileAsync(string filePath, CancellationToken ct)
        {
            if (File.Exists(filePath)) File.Delete(filePath);
            return Task.CompletedTask;
        }
        public Task<string> EnsureBackupsFolderAsync(CancellationToken ct)
        {
            var b = Path.Combine(_dir, "backups");
            Directory.CreateDirectory(b);
            return Task.FromResult(b);
        }
        public Task<string> EnsureRootFolderAsync(CancellationToken ct)
        {
            Directory.CreateDirectory(_dir);
            return Task.FromResult(_dir);
        }
        public Task<bool> FileExistsAsync(string filePath, CancellationToken ct) => Task.FromResult(File.Exists(filePath));
        public string GetDefaultRootFolder() => _dir;
        public Task<string> ReadTextAsync(string filePath, CancellationToken ct) => File.ReadAllTextAsync(filePath, ct);
        public async Task<string> WriteTextAsync(string filePath, string content, CancellationToken ct)
        {
            var d = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(d)) Directory.CreateDirectory(d);
            await File.WriteAllTextAsync(filePath, content, ct);
            return filePath;
        }
    }

    [Fact]
    public async Task SaveAndLoadJson_Works()
    {
        var fs = new InMemoryFileService();
        var repo = new JsonSetListRepository(fs);
        var s = new SetList { Name = "Party" };
        s.Tracks.Add(new TrackEntry { Title = "T1", Artist = "A1", Duration = TimeSpan.FromSeconds(60), FilePath = "C:/x.mp3" });

        await repo.SaveAsync(s, CancellationToken.None);
        var all = await repo.GetAllAsync(CancellationToken.None);
        Assert.Single(all);
        Assert.Equal("Party", all[0].Name);
        Assert.Equal(1, all[0].Tracks.Count);
    }

    [Fact]
    public void Reorder_Tracks_Works()
    {
        var s = new SetList { Name = "Order" };
        var t1 = new TrackEntry { Title = "1", Artist = "A", Duration = TimeSpan.FromSeconds(10), FilePath = "a" };
        var t2 = new TrackEntry { Title = "2", Artist = "A", Duration = TimeSpan.FromSeconds(10), FilePath = "b" };
        s.Tracks.Add(t1);
        s.Tracks.Add(t2);
        s.Tracks.Move(1, 0);
        Assert.Equal(t2, s.Tracks[0]);
    }
}