using Microsoft.AspNetCore.StaticFiles;

using SecretSanta.TelegramApi.Attributes;
using SecretSanta.TelegramApi.Services.Interfaces;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace SecretSanta.TelegramApi.Services;

[RequiredService(InjectionType.Singleton, typeof(IImageService), ServiceEnvironment.Production)]
public sealed class ImageService(ITelegramBotClient telegramBot) : IImageService
{
    public async Task<IReadOnlyList<string>> UploadAsync(
        long telegramUserId,
        IReadOnlyList<(Stream Image, string FileName)> images,
        string? caption,
        CancellationToken cancellationToken = default)
    {
        if (images.Count == 1)
        {
            var sentPhoto = await telegramBot.SendPhoto(
                telegramUserId,
                ToInputFile(images[0]),
                caption: caption,
                cancellationToken: cancellationToken);

            return [GetPhotoFileId(sentPhoto.Photo)];
        }

        var media = images
            .Select(image => new InputMediaPhoto(ToInputFile(image)))
            .ToArray();
        media[0].Caption = caption;

        var sentMedia = await telegramBot.SendMediaGroup(
            telegramUserId,
            media,
            cancellationToken: cancellationToken);

        return [.. sentMedia.Select(sentImage => GetPhotoFileId(sentImage.Photo))];
    }

    public async Task<ImageDownload?> DownloadAsync(
        string fileId,
        CancellationToken cancellationToken = default)
    {
        var telegramFile = await telegramBot.GetFile(fileId, cancellationToken);
        var filePath = telegramFile.FilePath
            ?? throw new InvalidOperationException("Telegram returned a file without a path.");

        var imageStream = new MemoryStream();
        await telegramBot.DownloadFile(filePath, imageStream, cancellationToken);
        imageStream.Position = 0;

        var contentTypeProvider = new FileExtensionContentTypeProvider();
        var contentType = contentTypeProvider.TryGetContentType(filePath, out var detectedType)
            ? detectedType
            : "application/octet-stream";

        return new ImageDownload(imageStream, contentType);
    }

    private static InputFile ToInputFile((Stream Image, string FileName) image)
    {
        var safeFileName = Path.GetFileName(image.FileName);
        return InputFile.FromStream(
            image.Image,
            string.IsNullOrWhiteSpace(safeFileName) ? "wish-image" : safeFileName);
    }

    private static string GetPhotoFileId(IReadOnlyList<PhotoSize>? photoSizes)
        => photoSizes?.LastOrDefault()?.FileId
            ?? throw new InvalidOperationException("Telegram did not return a file ID for the uploaded image.");
}
