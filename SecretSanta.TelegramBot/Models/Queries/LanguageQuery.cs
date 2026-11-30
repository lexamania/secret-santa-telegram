using SecretSanta.Localization.Services;
using SecretSanta.TelegramBot.Models.Queries.Base;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.Queries;

public class LanguageQuery(
    ServicesContext services,
    CultureSwitcher cultureSwitcher)
    : IBotQuery
{
    public const string Query = "language:";

    public async Task ExecuteAsync(CallbackQuery query, string data)
    {
        var languageCode = data;
        var language = LanguageManager.Languages
            .FirstOrDefault(candidate => candidate.Code == languageCode);

        if (language is null)
        {
            await services.Notifications.AnswerCallbackQuery(
                query.Id,
                message: services.Localizer.Messages.LanguageSelectionError);
            return;
        }

        var user = await services.Database.Users.GetOrCreateAsync(
            query.From.Id,
            query.From.Username,
            query.From.LanguageCode);
        await services.Database.Users.UpdateLanguageAsync(user, language.Code);

        using (cultureSwitcher.UseCulture(language.Code))
        {
            await services.Notifications.AnswerCallbackQuery(query.Id);

            if (query.Message is { } message)
            {
                await services.Notifications.EditMessage(
                    message.Chat.Id,
                    message.MessageId,
                    string.Format(
                        services.Localizer.Messages.LanguageSelected,
                        language.Name),
                    KeyboardUtil.GetLanguagesKeyboard(language.Code));
            }
        }
    }
}
