using SecretSanta.Shared.Storage.Entities;

namespace SecretSanta.Shared.Extensions;

public static class RoomExtensions
{
    extension(PartyRoomEntity room)
    {
        public bool HasParticipant(long telegramUserId)
            => room.Participants.Any(p => p.TelegramUserId == telegramUserId);

        public ParticipantEntity GetParticipant(long telegramUserId)
            => room.Participants.First(p => p.TelegramUserId == telegramUserId);
    }
}
