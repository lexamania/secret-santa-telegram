using SecretSanta.TelegramBot.Models.Commands.Base;

namespace SecretSanta.TelegramBot.Extensions;

public static class IBotCommandExtensions
{
    extension(IBotCommand command)
    {
        public bool HasAccess(bool isAdmin)
            => command.Access == AccessRights.Default
                || (command.Access == AccessRights.Admin && isAdmin)
                || (command.Access == AccessRights.NotForAdmin && !isAdmin);
    }
}
