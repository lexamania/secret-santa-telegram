using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

using SecretSanta.Localization.Localizers;
using SecretSanta.Localization.Services;
using SecretSanta.TelegramApi.Extensions;
using SecretSanta.TelegramApi.Models;
using SecretSanta.TelegramApi.Services;
using Telegram.Bot;

namespace SecretSanta.TelegramApi.Endpoints;

public static class MiniAppApi
{
    extension(IEndpointRouteBuilder app)
    {
        public void UseEndpoints()
        {
            app.MapGet("/api/health", HealthCheck);
            app.MapGet("/api/localization", GetLocalization);
            app.MapGet("/api/languages", GetLanguages);
            app.MapPost("/api/session", RegisterSession);
            app.MapPut("/api/session/language", UpdateLanguage);

            app.MapPost("/api/rooms", CreateRoom);
            app.MapGet("/api/rooms", GetRooms);
            app.MapGet("/api/rooms/search/{roomId:guid}", SearchRoom);
            app.MapGet("/api/rooms/{roomId:guid}", GetRoom);
            app.MapPost("/api/rooms/{roomId:guid}/join", JoinRoom);
            app.MapDelete("/api/rooms/{roomId:guid}/participants/{participantTelegramUserId:long}", RemoveParticipant);
            app.MapPut("/api/rooms/{roomId:guid}", UpdateRoom);
            app.MapDelete("/api/rooms/{roomId:guid}", DeleteRoom);
            app.MapPost("/api/rooms/{roomId:guid}/excluded-pairs", AddExcludedPair);
            app.MapDelete(
                "/api/rooms/{roomId:guid}/excluded-pairs/{firstParticipantId:long}/{secondParticipantId:long}",
                RemoveExcludedPair);

            app.MapPost("/api/rooms/{roomId:guid}/me/wishes", AddWish)
                .DisableAntiforgery()
                .WithMetadata(new RequestSizeLimitAttribute(21 * 1024 * 1024));
            app.MapDelete("/api/rooms/{roomId:guid}/me/wishes/{wishIndex:int}", RemoveWish);

            app.MapPost("/api/rooms/{roomId:guid}/start-santa", StartSanta);

            app.MapGet("/api/images", GetImage);
        }
    }

    internal sealed record UpdateRoomRequest(string? Title, string? Description);
    internal sealed record CreateRoomRequest(string? Title, string? Description, string? AdminName);
    internal sealed record JoinRoomRequest(string Name);
    internal sealed record LanguageRequest(string Language);
    internal sealed record ExcludedPairRequest(long FirstParticipantId, long SecondParticipantId);

    internal static IResult HealthCheck()
        => Results.Ok(new { status = "ok" });

    internal static IResult GetLocalization(string? language, WebAppLocalizer localizer)
        => Results.Ok(localizer.GetStrings(language));

    internal static IResult GetLanguages()
        => Results.Ok(LanguageManager.Languages);

    private static async Task<IResult> RegisterSession(
        HttpContext context,
        UsersService usersService,
        CancellationToken cancellationToken)
    {
        var result = await usersService.RegisterSession(
            context.GetTelegramInitData().User,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> UpdateLanguage(
        LanguageRequest request,
        HttpContext context,
        UsersService usersService,
        CancellationToken cancellationToken)
    {
        var result = await usersService.UpdateLanguage(
            context.GetTelegramInitData().User,
            request.Language,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> GetRooms(
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.GetRoomsAsync(
            context.GetTelegramInitData().User.Id,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> CreateRoom(
        CreateRoomRequest request,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var user = context.GetTelegramInitData().User;
        var result = await roomsService.CreateRoomAsync(
            user.Id,
            request.Title,
            request.Description,
            request.AdminName,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> SearchRoom(
        Guid roomId,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.SearchRoomAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> JoinRoom(
        Guid roomId,
        JoinRoomRequest request,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.JoinRoomAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            request.Name,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> RemoveParticipant(
        Guid roomId,
        long participantTelegramUserId,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.RemoveParticipantAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            participantTelegramUserId,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> GetRoom(
        Guid roomId,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.GetRoomAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> UpdateRoom(
        Guid roomId,
        UpdateRoomRequest request,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.UpdateRoomAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            request.Title,
            request.Description,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> DeleteRoom(
        Guid roomId,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.DeleteRoomAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> AddExcludedPair(
        Guid roomId,
        ExcludedPairRequest request,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.AddExcludedPairAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            request.FirstParticipantId,
            request.SecondParticipantId,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> RemoveExcludedPair(
        Guid roomId,
        long firstParticipantId,
        long secondParticipantId,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.RemoveExcludedPairAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            firstParticipantId,
            secondParticipantId,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> StartSanta(
        Guid roomId,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var initData = context.GetTelegramInitData();
        var result = await roomsService.StartSantaAsync(
            roomId,
            initData.User.Id,
            initData.User.LanguageCode,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> AddWish(
        Guid roomId,
        HttpContext context,
        RoomsService roomsService,
        IFormFileCollection? images,
        [FromForm] string? message,
        CancellationToken cancellationToken)
    {
        ServiceResult<bool> result;
        var uploadedImages = images?.ToList() ?? [];
        if (uploadedImages.Count == 0)
        {
            result = await roomsService.AddWishAsync(
                roomId,
                context.GetTelegramInitData().User.Id,
                message,
                cancellationToken);
        }

        else if (uploadedImages.Count > 10
                 || uploadedImages.Sum(image => image.Length) > 20 * 1024 * 1024
                 || uploadedImages.Any(image =>
                     image.Length is 0 or > 10 * 1024 * 1024
                     || !image.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)))
        {
            return Results.BadRequest(new { error = "Choose up to 10 images, 10 MB each and 20 MB total." });
        }
        else
        {
            var imageStreams = new List<(Stream Image, string FileName)>();
            try
            {
                foreach (var uploadedImage in uploadedImages)
                {
                    imageStreams.Add((uploadedImage.OpenReadStream(), uploadedImage.FileName));
                }

                result = await roomsService.AddImageWishAsync(
                    roomId,
                    context.GetTelegramInitData().User.Id,
                    imageStreams,
                    message,
                    cancellationToken);
            }
            finally
            {
                foreach (var imageStream in imageStreams)
                {
                    await imageStream.Image.DisposeAsync();
                }
            }
        }

        return ToHttpResult(result);
    }

    private static async Task<IResult> RemoveWish(
        Guid roomId,
        int wishIndex,
        HttpContext context,
        RoomsService roomsService,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.RemoveWishAsync(
            roomId,
            context.GetTelegramInitData().User.Id,
            wishIndex,
            cancellationToken);

        return ToHttpResult(result);
    }

    private static async Task<IResult> GetImage(
        [FromQuery] string? fileId,
        ITelegramBotClient telegramBot,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(fileId) || fileId.Length > 512)
        {
            return Results.BadRequest(new { error = "A valid Telegram file ID is required." });
        }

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

        return Results.File(imageStream, contentType);
    }

    private static IResult ToHttpResult<T>(ServiceResult<T> result)
    {
        return result.Status switch
        {
            ServiceResultStatus.Success => Results.Ok(result.Value),
            ServiceResultStatus.NotFound => Results.NotFound(new { error = result.Error }),
            ServiceResultStatus.Conflict => Results.Conflict(new { error = result.Error }),
            ServiceResultStatus.Invalid => Results.BadRequest(new { error = result.Error }),
            _ => throw new InvalidOperationException($"Unexpected service result status: {result.Status}.")
        };
    }

}
