using Microsoft.Extensions.Logging;

using SecretSanta.Localization.Services;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.TelegramBot.Attributes;

using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace SecretSanta.TelegramBot.Services.Brokers;

[RequiredService(InjectionType.Singleton)]
public class MessageBroker(
    ServicesContext services,
    CultureSwitcher cultureSwitcher,
    ILogger<MessageBroker> logger)
{
    public async Task OnMessage(Message msg, UpdateType type)
    {
        var user = msg.From is not null
            ? await services.Database.Users.GetOrCreateAsync(
                msg.From.Id,
                msg.From.Username,
                msg.From.LanguageCode)
            : await services.Database.Users.GetOrCreateAsync(msg.Chat.Id, msg.Chat.Username);

        var botUser = await services.Database.BotUsers.GetOrCreateAsync(user.TelegramUserId);
        var language = LanguageManager.GetSupportedLanguage(user.PrefferedLanguage);

        using (cultureSwitcher.UseCulture(language))
        {
            try
            {
                if (!await services.GlobalHandler.HandleMessage(msg, botUser))
                {
                    LogError("Message was not handled for chat {ChatId}. ",
                        msg, type, botUser);
                    await services.Notifications.SendMessage(
                        msg.Chat.Id,
                        services.Localizer.Messages.ErrServer);
                    await services.GlobalHandler.ResetStateAsync(msg.Chat, user.TelegramUserId);
                }
            }
            catch (Exception ex)
            {
                LogError("Failed to process update for chat {ChatId}. ",
                    msg, type, botUser, ex);

                await services.Notifications.SendMessage(
                    msg.Chat.Id,
                    services.Localizer.Messages.ErrServer);
                await services.GlobalHandler.ResetStateAsync(msg.Chat, user.TelegramUserId);
            }

            await services.GlobalHandler.UpdateCommandsAsync(
                msg.Chat,
                user.TelegramUserId,
                language);
        }
    }

    private void LogError(
        string errorMessage,
        Message msg,
        UpdateType type,
        BotUserEntity botUser,
        Exception? innerException = default)
    {
        logger.LogError(innerException,
            errorMessage +
            "Update type: {UpdateType}, message type: {MessageType}, " +
            "text: {MessageText}, state: {CurrentState}, " +
            "selected room: {SelectedRoom}.",
            msg.Chat.Id,
            type,
            msg.Type,
            msg.Text,
            botUser.CurrentState,
            botUser.SelectedRoom);
    }
}
