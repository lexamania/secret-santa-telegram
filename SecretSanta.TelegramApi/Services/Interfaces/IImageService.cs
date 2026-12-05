namespace SecretSanta.TelegramApi.Services.Interfaces;

public interface IImageService
{
    Task<IReadOnlyList<string>> UploadAsync(
        long telegramUserId,
        IReadOnlyList<(Stream Image, string FileName)> images,
        string? caption,
        CancellationToken cancellationToken = default);

    Task<ImageDownload?> DownloadAsync(
        string fileId,
        CancellationToken cancellationToken = default);
}

public sealed record ImageDownload(Stream Stream, string ContentType);
