using SecretSanta.TelegramApi.Attributes;
using SecretSanta.TelegramApi.Services.Interfaces;

namespace SecretSanta.TelegramApi.TestData;

[RequiredService(InjectionType.Singleton, typeof(IImageService), ServiceEnvironment.Development)]
public sealed class TestImageService : IImageService
{
    public Task<IReadOnlyList<string>> UploadAsync(
        long telegramUserId,
        IReadOnlyList<(Stream Image, string FileName)> images,
        string? caption,
        CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<string>>([]);

    public Task<ImageDownload?> DownloadAsync(
        string fileId,
        CancellationToken cancellationToken = default)
        => Task.FromResult<ImageDownload?>(null);
}
