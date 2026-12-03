using SecretSanta.Localization.Services;
using SecretSanta.TelegramBot.Attributes;
using SecretSanta.TelegramBot.Models.Queries;
using SecretSanta.TelegramBot.Models.Queries.Base;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Services.Brokers;

[RequiredService(InjectionType.Transient)]
public class QueryBroker(
    ServicesContext services,
    CultureSwitcher cultureSwitcher)
{
    private readonly Dictionary<string, IBotQuery> _queries = new()
    {
        [LanguageQuery.Query] = new LanguageQuery(services, cultureSwitcher),
        [DeleteRoomQuery.Query] = new DeleteRoomQuery(services, cultureSwitcher)
    };

    public async Task OnUpdate(Update update)
    {
        var query = update.CallbackQuery;
        if (query?.Data is not { } data)
            return;

        foreach (var q in _queries)
        {
            if (!data.StartsWith(q.Key, StringComparison.Ordinal))
                continue;

            await q.Value.ExecuteAsync(query, data[q.Key.Length..]);
            break;
        }

        var user = await services.Database.Users.GetOrCreateAsync(
            query.From.Id,
            query.From.Username,
            query.From.LanguageCode);
        var language = LanguageManager.GetSupportedLanguage(user.PrefferedLanguage);

        using (cultureSwitcher.UseCulture(language))
        {
            if (query.Message is { } message)
            {
                await services.GlobalHandler.UpdateCommandsAsync(
                    message.Chat,
                    query.From.Id,
                    language);
            }
        }
    }
}
