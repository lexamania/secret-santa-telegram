using LiteDB;

namespace SecretSanta.Shared.Storage.Entities;

public class BotUserEntity
{
    [BsonId] public long TelegramUserId { get; set; }
    public string? CurrentState { get; set; }
    [BsonRef("rooms")] public PartyRoomEntity? SelectedRoom { get; set; }
}
