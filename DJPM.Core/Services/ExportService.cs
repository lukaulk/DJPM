using System.Text;
using DJPM.Core.Models;
using DJPM.Core.Services.Abstractions;

namespace DJPM.Core.Services;

public sealed class ExportService : IExportService
{
    private readonly IFileService _fileService;
    public ExportService(IFileService fileService)
    {
        _fileService = fileService;
    }

    public async Task<string> ExportToM3UAsync(SetList setList, string? targetFolder, CancellationToken ct)
    {
        var root = targetFolder ?? await _fileService.EnsureRootFolderAsync(ct);
        var fileName = $"{setList.Slug}.m3u";
        var fullPath = Path.Combine(root, fileName);

        var sb = new StringBuilder();
        sb.AppendLine("#EXTM3U");
        foreach (var t in setList.Tracks)
        {
            var durationSec = (int)Math.Round(t.Duration.TotalSeconds);
            sb.AppendLine($"#EXTINF:{durationSec},{t.Artist} - {t.Title}");
            sb.AppendLine(t.FilePath);
        }

        await _fileService.WriteTextAsync(fullPath, sb.ToString(), ct);
        return fullPath;
    }
}


