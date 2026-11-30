using SecretSanta.TelegramBot.Enums;
using SecretSanta.TelegramBot.Models.Commands.Base;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.Commands.General;

public sealed class SetLanguageBotCommand(ServicesContext services)
    : BotCommandBase(BotCommandsList.Language)
{
    public override Task Execute(Chat chat, MessageContext context)
        => services.Notifications.SendStagedMessage(
            chat.Id,
            services.Localizer.Messages.LanguagePrompt,
            KeyboardUtil.GetLanguagesKeyboard(context.User.PrefferedLanguage));
}
