using SecretSanta.Shared.Storage.Entities;

namespace SecretSanta.Shared.Extensions;

public static class UserExtensions
{
    extension(BotUserEntity user)
    {
        public bool IsAdmin()
            => user.SelectedRoom is { } room
                && room.AdminTelegramUserId == user.TelegramUserId;
    }
}
