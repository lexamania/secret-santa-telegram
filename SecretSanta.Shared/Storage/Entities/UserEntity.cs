using LiteDB;

namespace SecretSanta.Shared.Storage.Entities;

public class UserEntity
{
    [BsonId] public long TelegramUserId { get; set; }
    public string? Username { get; set; }
    public string? PrefferedLanguage { get; set; }
}
