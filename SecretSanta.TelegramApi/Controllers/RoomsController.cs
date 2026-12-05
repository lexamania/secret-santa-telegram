using Microsoft.AspNetCore.Mvc;

using SecretSanta.TelegramApi.Consts;
using SecretSanta.TelegramApi.Extensions;
using SecretSanta.TelegramApi.Models;
using SecretSanta.TelegramApi.Services.Interfaces;

namespace SecretSanta.TelegramApi.Controllers;

[Route("api/rooms")]
[ApiController]
public class RoomsController(IRoomsService roomsService) : ControllerBase
{
    public sealed record UpdateRoomRequest(string? Title, string? Description);
    public sealed record CreateRoomRequest(string? Title, string? Description, string? AdminName);
    public sealed record JoinRoomRequest(string Name);
    public sealed record ExcludedPairRequest(long FirstParticipantId, long SecondParticipantId);

    [HttpGet()]
    public async Task<IResult> GetRooms(CancellationToken cancellationToken)
    {
        var result = await roomsService.GetRoomsAsync(
            HttpContext.GetTelegramInitData().User.Id,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpPost()]
    public async Task<IResult> CreateRoom(
        CreateRoomRequest request,
        CancellationToken cancellationToken)
    {
        var user = HttpContext.GetTelegramInitData().User;
        var result = await roomsService.CreateRoomAsync(
            user.Id,
            request.Title,
            request.Description,
            request.AdminName,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpGet("search/{roomId:guid}")]
    public async Task<IResult> SearchRoom(
        Guid roomId,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.SearchRoomAsync(
            roomId,
            HttpContext.GetTelegramInitData().User.Id,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpPost("{roomId:guid}/join")]
    public async Task<IResult> JoinRoom(
        Guid roomId,
        JoinRoomRequest request,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.JoinRoomAsync(
            roomId,
            HttpContext.GetTelegramInitData().User.Id,
            request.Name,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpDelete("{roomId:guid}/participants/{participantTelegramUserId:long}")]
    public async Task<IResult> RemoveParticipant(
        Guid roomId,
        long participantTelegramUserId,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.RemoveParticipantAsync(
            roomId,
            HttpContext.GetTelegramInitData().User.Id,
            participantTelegramUserId,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpGet("{roomId:guid}")]
    public async Task<IResult> GetRoom(
        Guid roomId,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.GetRoomAsync(
            roomId,
            HttpContext.GetTelegramInitData().User.Id,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpPut("{roomId:guid}")]
    public async Task<IResult> UpdateRoom(
        Guid roomId,
        UpdateRoomRequest request,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.UpdateRoomAsync(
            roomId,
            HttpContext.GetTelegramInitData().User.Id,
            request.Title,
            request.Description,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpDelete("{roomId:guid}")]
    public async Task<IResult> DeleteRoom(
        Guid roomId,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.DeleteRoomAsync(
            roomId,
            HttpContext.GetTelegramInitData().User.Id,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpPost("{roomId:guid}/excluded-pairs")]
    public async Task<IResult> AddExcludedPair(
        Guid roomId,
        ExcludedPairRequest request,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.AddExcludedPairAsync(
            roomId,
            HttpContext.GetTelegramInitData().User.Id,
            request.FirstParticipantId,
            request.SecondParticipantId,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpDelete("{roomId:guid}/excluded-pairs")]
    public async Task<IResult> RemoveExcludedPair(
        Guid roomId,
        [FromQuery] long firstParticipantId,
        [FromQuery] long secondParticipantId,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.RemoveExcludedPairAsync(
            roomId,
            HttpContext.GetTelegramInitData().User.Id,
            firstParticipantId,
            secondParticipantId,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpPost("{roomId:guid}/me/wishes")]
    [RequestSizeLimit(ImageConsts.MaxRequestSize)]
    [IgnoreAntiforgeryToken]
    public async Task<IResult> AddWish(
        Guid roomId,
        [FromForm] IFormFileCollection? images,
        [FromForm] string? message,
        CancellationToken cancellationToken)
    {
        var uploadedImages = images?.ToList() ?? [];
        if (uploadedImages.Count == 0)
        {
            var result = await roomsService.AddWishAsync(
                roomId,
                HttpContext.GetTelegramInitData().User.Id,
                message,
                cancellationToken);
            return result.ToHttpResult();
        }

        if (uploadedImages.Count > 10
            || uploadedImages.Sum(image => image.Length) > ImageConsts.MaxUploadedSize
            || uploadedImages.Any(image =>
                image.Length is 0 or > ImageConsts.MaxImageSize
                || !image.ContentType.StartsWith(
                    ImageConsts.ContentType,
                    StringComparison.OrdinalIgnoreCase)))
        {
            return Results.BadRequest(new { error = "Choose up to 10 images, 10 MB each and 20 MB total." });
        }

        var imageStreams = new List<(Stream Image, string FileName)>();
        try
        {
            foreach (var uploadedImage in uploadedImages)
            {
                imageStreams.Add((uploadedImage.OpenReadStream(), uploadedImage.FileName));
            }

            var result = await roomsService.AddImageWishAsync(
                roomId,
                HttpContext.GetTelegramInitData().User.Id,
                imageStreams,
                message,
                cancellationToken);
            return result.ToHttpResult();
        }
        finally
        {
            foreach (var imageStream in imageStreams)
            {
                await imageStream.Image.DisposeAsync();
            }
        }
    }

    [HttpDelete("{roomId:guid}/me/wishes/{wishIndex:int}")]
    public async Task<IResult> RemoveWish(
        Guid roomId,
        int wishIndex,
        CancellationToken cancellationToken)
    {
        var result = await roomsService.RemoveWishAsync(
            roomId,
            HttpContext.GetTelegramInitData().User.Id,
            wishIndex,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpPost("{roomId:guid}/start-santa")]
    public async Task<IResult> StartSanta(
        Guid roomId,
        CancellationToken cancellationToken)
    {
        var initData = HttpContext.GetTelegramInitData();
        var result = await roomsService.StartSantaAsync(
            roomId,
            initData.User.Id,
            initData.User.LanguageCode,
            cancellationToken);

        return result.ToHttpResult();
    }
}
