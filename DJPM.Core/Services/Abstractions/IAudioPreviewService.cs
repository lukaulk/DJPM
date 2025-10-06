namespace DJPM.Core.Services.Abstractions;

public interface IAudioPreviewService
{
    Task PlayPreviewAsync(string filePath, TimeSpan startAt, TimeSpan duration, CancellationToken ct);
    Task StopAsync(CancellationToken ct);
}


