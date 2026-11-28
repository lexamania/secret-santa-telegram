using SecretSanta.Shared.Models;
using SecretSanta.Shared.Storage;
using SecretSanta.TelegramApi.Attributes;
using SecretSanta.TelegramApi.Models;

namespace SecretSanta.TelegramApi.Services;

[RequiredService(InjectionType.Singleton)]
public sealed class RoomsService(ISantaDatabase database)
{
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
        if (room is null || room.Participants.All(
                participant => participant.TelegramUserId != telegramUserId))
        {
            return ServiceResult<RoomDetails>.NotFound("Room not found.");
        }

        var details = new RoomDetails(
            room.Id.Value,
            room.Title,
            room.Description,
            room.AdminTelegramUserId == telegramUserId,
            room.SantaPlayed,
            room.Participants
                .Select(participant => new RoomParticipant(
                    participant.CustomName,
                    participant.TelegramUserId == room.AdminTelegramUserId))
                .ToList());

        return ServiceResult<RoomDetails>.Success(details);
    }
}
