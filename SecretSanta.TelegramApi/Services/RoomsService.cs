using SecretSanta.Shared.Extensions;
using SecretSanta.Shared.Models;
using SecretSanta.Shared.Storage;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.TelegramApi.Attributes;
using SecretSanta.TelegramApi.Models;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace SecretSanta.TelegramApi.Services;

[RequiredService(InjectionType.Singleton)]
public sealed class RoomsService(ISantaDatabase database, ITelegramBotClient telegramBot)
{
    private const int MaxWishMessageLength = 1000;

    public async Task<ServiceResult<IReadOnlyList<RoomListItem>>> GetRoomsAsync(
        long telegramUserId,
        CancellationToken cancellationToken = default)
    {
        var rooms = (await database.Rooms.GetByParticipantAsync(telegramUserId, cancellationToken))
            .Select(room => new RoomListItem(
                room.Id.Value,
                room.Title,
                room.Description,
                room.Participants.Count,
                room.AdminTelegramUserId == telegramUserId,
                room.SantaPlayed))
            .ToList();

        return ServiceResult<IReadOnlyList<RoomListItem>>.Success(rooms);
    }

    public async Task<ServiceResult<RoomDetails>> GetRoomAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken = default)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        if (room is null || !room.HasParticipant(telegramUserId))
        {
            return ServiceResult<RoomDetails>.NotFound("Room not found.");
        }

        var participant = room.Participants.First(candidate => candidate.TelegramUserId == telegramUserId);
        var details = new RoomDetails(
            room.Id.Value,
            room.Title,
            room.Description,
            room.AdminTelegramUserId == telegramUserId,
            room.SantaPlayed,
            room.Participants
                .Select(candidate => new RoomParticipant(
                    candidate.CustomName,
                    candidate.TelegramUserId == room.AdminTelegramUserId,
                    candidate.TelegramUserId == telegramUserId))
                .ToList(),
            new RoomProfile(
                participant.CustomName,
                participant.Username,
                participant.Wishes
                    .Select(wish => new RoomWish(wish.Message, wish.ImageIds.Count))
                    .ToList()),
            true);

        return ServiceResult<RoomDetails>.Success(details);
    }

    public async Task<ServiceResult<bool>> AddWishAsync(
        Guid roomId,
        long telegramUserId,
        string? message,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return ServiceResult<bool>.Invalid("Wish text is required.");
        }

        var validation = ValidateMessage(message, MaxWishMessageLength);
        if (validation is not null)
        {
            return ServiceResult<bool>.Invalid(validation);
        }

        var result = await GetParticipantAsync(roomId, telegramUserId, cancellationToken);
        if (result is null)
        {
            return ServiceResult<bool>.NotFound("Room not found.");
        }

        result.Value.Participant.Wishes.Add(new UserWishEntity
        {
            Message = message!.Trim()
        });
        await database.Rooms.UpdateAsync(result.Value.Room, cancellationToken);

        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> AddImageWishAsync(
        Guid roomId,
        long telegramUserId,
        IReadOnlyList<(Stream Image, string FileName)> images,
        string? message,
        CancellationToken cancellationToken = default)
    {
        if (images.Count is 0 or > 10)
        {
            return ServiceResult<bool>.Invalid("Choose between 1 and 10 images.");
        }

        var validation = ValidateMessage(message, MaxWishMessageLength);
        if (validation is not null)
        {
            return ServiceResult<bool>.Invalid(validation);
        }

        var result = await GetParticipantAsync(roomId, telegramUserId, cancellationToken);
        if (result is null)
        {
            return ServiceResult<bool>.NotFound("Room not found.");
        }

        var caption = string.IsNullOrWhiteSpace(message) ? null : message.Trim();
        List<string> fileIds;
        if (images.Count == 1)
        {
            var sentPhoto = await telegramBot.SendPhoto(
                telegramUserId,
                ToInputFile(images[0]),
                caption: caption,
                cancellationToken: cancellationToken);
            fileIds = [GetPhotoFileId(sentPhoto.Photo)];
        }
        else
        {
            var media = images
                .Select(image => new InputMediaPhoto(ToInputFile(image)))
                .ToArray();
            media[0].Caption = caption;
            var sentMedia = await telegramBot.SendMediaGroup(
                telegramUserId,
                media,
                cancellationToken: cancellationToken);
            fileIds = sentMedia.Select(sentImage => GetPhotoFileId(sentImage.Photo)).ToList();
        }

        result.Value.Participant.Wishes.Add(new UserWishEntity
        {
            Message = string.IsNullOrWhiteSpace(message) ? null : message.Trim(),
            ImageIds = fileIds
        });
        await database.Rooms.UpdateAsync(result.Value.Room, cancellationToken);

        return ServiceResult<bool>.Success(true);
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

    public async Task<ServiceResult<bool>> RemoveWishAsync(
        Guid roomId,
        long telegramUserId,
        int wishIndex,
        CancellationToken cancellationToken = default)
    {
        var result = await GetParticipantAsync(roomId, telegramUserId, cancellationToken);
        if (result is null)
        {
            return ServiceResult<bool>.NotFound("Room not found.");
        }

        if (wishIndex < 0 || wishIndex >= result.Value.Participant.Wishes.Count)
        {
            return ServiceResult<bool>.NotFound("Wish not found.");
        }

        result.Value.Participant.Wishes.RemoveAt(wishIndex);
        await database.Rooms.UpdateAsync(result.Value.Room, cancellationToken);

        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<string>> GetWishImageFileIdAsync(
        Guid roomId,
        long telegramUserId,
        int wishIndex,
        int imageIndex,
        CancellationToken cancellationToken = default)
    {
        var result = await GetParticipantAsync(roomId, telegramUserId, cancellationToken);
        if (result is null)
        {
            return ServiceResult<string>.NotFound("Room not found.");
        }

        var wishes = result.Value.Participant.Wishes;
        if (wishIndex < 0
            || wishIndex >= wishes.Count
            || imageIndex < 0
            || imageIndex >= wishes[wishIndex].ImageIds.Count)
        {
            return ServiceResult<string>.NotFound("Wish image not found.");
        }

        return ServiceResult<string>.Success(wishes[wishIndex].ImageIds[imageIndex]);
    }

    private async Task<(PartyRoomEntity Room, ParticipantEntity Participant)?> GetParticipantAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        var participant = room?.Participants.FirstOrDefault(
            candidate => candidate.TelegramUserId == telegramUserId);

        return room is not null && participant is not null
            ? (room, participant)
            : null;
    }

    private static string? ValidateMessage(string? message, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return null;
        }

        return message.Trim().Length <= maxLength
            ? null
            : $"Wish text must be {maxLength} characters or fewer.";
    }
}
