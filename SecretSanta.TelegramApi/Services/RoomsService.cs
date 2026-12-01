using SecretSanta.Localization.Localizers;
using SecretSanta.Shared.Extensions;
using SecretSanta.Shared.Models;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.Shared.Storage.Interfaces;
using SecretSanta.Shared.Utils;
using SecretSanta.TelegramApi.Attributes;
using SecretSanta.TelegramApi.Models;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace SecretSanta.TelegramApi.Services;

[RequiredService(InjectionType.Singleton)]
public sealed class RoomsService(
    ISantaDatabase database,
    ITelegramBotClient telegramBot,
    WebAppLocalizer localizer)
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

    public async Task<ServiceResult<RoomListItem>> CreateRoomAsync(
        long telegramUserId,
        string? title,
        string? description,
        string? adminName,
        CancellationToken cancellationToken = default)
    {
        if (!ValidateField(title))
            return ServiceResult<RoomListItem>.Invalid(
                "Room title must be between 1 and 4096 characters.");
        if (!ValidateField(description))
            return ServiceResult<RoomListItem>.Invalid(
                "Room description must be between 1 and 4096 characters.");
        if (!ValidateField(adminName))
            return ServiceResult<RoomListItem>.Invalid(
                "The administrator's room name must be between 1 and 4096 characters.");

        var room = await database.Rooms.CreateAsync(
            telegramUserId,
            title!.Trim(),
            description!.Trim(),
            adminName!.Trim(),
            cancellationToken);

        return ServiceResult<RoomListItem>.Success(new RoomListItem(
            room.Id.Value,
            room.Title,
            room.Description,
            room.Participants.Count,
            true,
            room.SantaPlayed));
    }

    public async Task<ServiceResult<RoomSearchItem>> SearchRoomAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken = default)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        if (room is null)
            return ServiceResult<RoomSearchItem>.NotFound("Room not found.");

        return ServiceResult<RoomSearchItem>.Success(new RoomSearchItem(
            room.Id.Value,
            room.Title,
            room.Description,
            room.Participants.Count,
            room.AdminTelegramUserId == telegramUserId,
            room.SantaPlayed,
            room.HasParticipant(telegramUserId)));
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

        var participant = room.GetParticipant(telegramUserId);
        var target = participant.TargetUserId is { } targetUserId
            ? room.GetParticipant(targetUserId)
            : null;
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
                    candidate.TelegramUserId == telegramUserId,
                    room.AdminTelegramUserId == telegramUserId
                        ? candidate.TelegramUserId
                        : null))
                .ToList(),
            room.AdminTelegramUserId == telegramUserId
                ? room.ExcludedPairs
                    .Select(pair =>
                    {
                        var first = room.Participants.FirstOrDefault(candidate =>
                            candidate.TelegramUserId == pair.FirstParticipantTelegramUserId);
                        var second = room.Participants.FirstOrDefault(candidate =>
                            candidate.TelegramUserId == pair.SecondParticipantTelegramUserId);
                        return first is null || second is null
                            ? null
                            : new RoomExcludedPair(
                                first.TelegramUserId,
                                first.CustomName,
                                second.TelegramUserId,
                                second.CustomName);
                    })
                    .OfType<RoomExcludedPair>()
                    .ToList()
                : [],
            new RoomProfile(
                participant.CustomName,
                participant.Username,
                participant.Wishes
                    .Select(wish => new RoomWish(wish.Message, wish.ImageIds))
                    .ToList()),
            target is null
                ? null
                : new RoomProfile(
                    target.CustomName,
                    target.Username,
                    target.Wishes
                        .Select(wish => new RoomWish(wish.Message, wish.ImageIds))
                        .ToList()),
            true);

        return ServiceResult<RoomDetails>.Success(details);
    }

    public async Task<ServiceResult<bool>> JoinRoomAsync(
        Guid roomId,
        long telegramUserId,
        string name,
        CancellationToken cancellationToken = default)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        if (room is null)
            return ServiceResult<bool>.NotFound("Room not found.");
        if (room.SantaPlayed)
            return ServiceResult<bool>.Conflict("The draw has already started.");
        if (room.HasParticipant(telegramUserId))
            return ServiceResult<bool>.Conflict("You are already a participant.");
        if (!ValidateField(name?.Trim()))
            return ServiceResult<bool>.Invalid("The room name must be between 1 and 4096 characters.");

        var user = await database.Users.GetByIdAsync(telegramUserId, cancellationToken);
        if (user is null)
            return ServiceResult<bool>.NotFound("Telegram user not found.");

        await database.Rooms.AddUserToRoomAsync(
            telegramUserId,
            room.Id,
            name!.Trim(),
            cancellationToken);
        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> AddExcludedPairAsync(
        Guid roomId,
        long telegramUserId,
        long firstParticipantId,
        long secondParticipantId,
        CancellationToken cancellationToken = default)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        if (room is null || room.AdminTelegramUserId != telegramUserId)
            return ServiceResult<bool>.NotFound("Room not found.");
        if (room.SantaPlayed)
            return ServiceResult<bool>.Conflict("The draw has already started.");
        if (firstParticipantId == secondParticipantId
            || !room.HasParticipant(firstParticipantId)
            || !room.HasParticipant(secondParticipantId))
        {
            return ServiceResult<bool>.Invalid("Choose two different room participants.");
        }
        if (room.ExcludedPairs.Any(pair => pair.Matches(firstParticipantId, secondParticipantId)))
            return ServiceResult<bool>.Conflict("This pair is already excluded.");

        room.ExcludedPairs.Add(new ExcludedPairEntity
        {
            FirstParticipantTelegramUserId = Math.Min(firstParticipantId, secondParticipantId),
            SecondParticipantTelegramUserId = Math.Max(firstParticipantId, secondParticipantId)
        });
        await database.Rooms.UpdateAsync(room, cancellationToken);
        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> RemoveExcludedPairAsync(
        Guid roomId,
        long telegramUserId,
        long firstParticipantId,
        long secondParticipantId,
        CancellationToken cancellationToken = default)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        if (room is null || room.AdminTelegramUserId != telegramUserId)
            return ServiceResult<bool>.NotFound("Room not found.");
        if (room.SantaPlayed)
            return ServiceResult<bool>.Conflict("The draw has already started.");

        var pairIndex = room.ExcludedPairs.FindIndex(pair =>
            pair.Matches(firstParticipantId, secondParticipantId));
        if (pairIndex < 0)
            return ServiceResult<bool>.NotFound("Excluded pair not found.");

        room.ExcludedPairs.RemoveAt(pairIndex);
        await database.Rooms.UpdateAsync(room, cancellationToken);
        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> RemoveParticipantAsync(
        Guid roomId,
        long telegramUserId,
        long participantTelegramUserId,
        CancellationToken cancellationToken = default)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        if (room is null || room.AdminTelegramUserId != telegramUserId)
            return ServiceResult<bool>.NotFound("Room not found.");
        if (room.SantaPlayed)
            return ServiceResult<bool>.Conflict("The draw has already started.");
        if (participantTelegramUserId == room.AdminTelegramUserId)
            return ServiceResult<bool>.Invalid("The room administrator cannot be removed.");
        if (!room.HasParticipant(participantTelegramUserId))
            return ServiceResult<bool>.NotFound("Participant not found.");

        await database.Rooms.RemoveUserFromRoomAsync(
            participantTelegramUserId,
            room.Id,
            cancellationToken);
        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> UpdateRoomAsync(
        Guid roomId,
        long telegramUserId,
        string? title,
        string? description,
        CancellationToken cancellationToken = default)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        if (room is null || room.AdminTelegramUserId != telegramUserId)
            return ServiceResult<bool>.NotFound("Room not found.");

        if (!ValidateField(title))
            return ServiceResult<bool>.Invalid("Room title must be between 1 and 4096 characters.");
        if (!ValidateField(description))
            return ServiceResult<bool>.Invalid("Room description must be 4096 characters or fewer.");

        room.Title = title!;
        room.Description = description!;
        await database.Rooms.UpdateAsync(room, cancellationToken);
        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> DeleteRoomAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken = default)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        if (room is null || room.AdminTelegramUserId != telegramUserId)
        {
            return ServiceResult<bool>.NotFound("Room not found.");
        }

        await database.Rooms.DeleteAsync(room.Id, cancellationToken);
        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> StartSantaAsync(
        Guid roomId,
        long telegramUserId,
        string? language,
        CancellationToken cancellationToken = default)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        if (room is null || room.AdminTelegramUserId != telegramUserId)
        {
            return ServiceResult<bool>.NotFound("Room not found.");
        }

        if (room.SantaPlayed)
        {
            return ServiceResult<bool>.Conflict("The draw has already started.");
        }
        if (room.Participants.Count < 2)
        {
            return ServiceResult<bool>.Invalid("At least two participants are required.");
        }

        var participants = room.Participants;
        var targets = SecretSantaAssignment.TryCreate(participants, room.ExcludedPairs);
        if (targets is null)
        {
            return ServiceResult<bool>.Invalid(
                "The excluded pairs make a valid draw impossible.");
        }

        for (var index = 0; index < participants.Count; index++)
        {
            participants[index].TargetUserId = targets[index];
        }

        room.SantaPlayed = true;
        await database.Rooms.UpdateAsync(room, cancellationToken);

        // Todo: MessageBuilder ot call via TGBOT or something like that
        var strings = localizer.GetStrings(language);
        var messages = participants.Select(participant =>
        {
            var target = participants.FirstOrDefault(candidate =>
                candidate.TelegramUserId == participant.TargetUserId)
                ?? throw new InvalidOperationException("The draw assigned an unknown participant.");
            var targetName = string.IsNullOrWhiteSpace(target.Username)
                ? target.CustomName
                : $"{target.CustomName} (@{target.Username})";
            var message = $"{strings["santaNotificationIntro"]} \"{room.Title}\": {targetName}";
            var wishes = target.Wishes
                .Where(wish => !string.IsNullOrWhiteSpace(wish.Message))
                .Select(wish => $"• {wish.Message}");
            var wishList = string.Join('\n', wishes);
            if (wishList.Length > 0)
            {
                message += $"\n\n{strings["santaNotificationWishes"]}\n{wishList}";
            }

            return telegramBot.SendMessage(
                participant.TelegramUserId,
                message,
                cancellationToken: CancellationToken.None);
        });

        await Task.WhenAll(messages);
        return ServiceResult<bool>.Success(true);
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

        result.Value.Participant.Wishes.Add(new ParticipantWishEntity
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

        result.Value.Participant.Wishes.Add(new ParticipantWishEntity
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

    private async Task<(PartyRoomEntity Room, ParticipantEntity Participant)?> GetParticipantAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken)
    {
        var room = await database.Rooms.GetByIdAsync(new RoomId(roomId), cancellationToken);
        var participant = room?.GetParticipant(telegramUserId);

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

    private static bool ValidateField(string? field)
        => field is { Length: > 0 and <= 4096 };
}
