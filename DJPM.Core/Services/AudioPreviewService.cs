using DJPM.Core.Services.Abstractions;

namespace DJPM.Core.Services;

// Minimal stub. Implementation can later use platform APIs for audio playback.
public sealed class AudioPreviewService : IAudioPreviewService
{
    public Task PlayPreviewAsync(string filePath, TimeSpan startAt, TimeSpan duration, CancellationToken ct)
    {
        // TODO: Integrate a lightweight player if needed on Windows
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}


