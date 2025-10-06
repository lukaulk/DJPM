using DJPM.Core.Models;

namespace DJPM.Core.Services.Abstractions;

public interface IExportService
{
    Task<string> ExportToM3UAsync(SetList setList, string? targetFolder, CancellationToken ct);
}


