using SecretSanta.TelegramBot.Enums;
using SecretSanta.TelegramBot.Models.Commands.Base;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.Commands.General;

public sealed class SetLanguageBotCommand(ServicesContext services)
    : BotCommandBase(BotCommandsList.Language)
{
    public override async Task Execute(Chat chat, MessageContext context)
    {
        var user = await services.Database.Users.GetByIdAsync(context.BotUser.TelegramUserId)
            ?? throw new InvalidOperationException("The user was not found.");

        await services.Notifications.SendStagedMessage(
            chat.Id,
            services.Localizer.Messages.LanguagePrompt,
            KeyboardUtil.GetLanguagesKeyboard(user.PrefferedLanguage));
    }
}
