using SecretSanta.Shared.Storage.Entities;

namespace SecretSanta.Shared.Extensions;

public static class UserExtensions
{
    extension(UserEntity user)
    {
        public bool IsAdmin(PartyRoomEntity room)
            => room.AdminTelegramUserId == user.TelegramUserId;
        public bool IsAdmin()
            => user.SelectedRoom is { } room && user.IsAdmin(room);
    }
}
