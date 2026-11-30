using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.Queries.Base;

public interface IBotQuery
{
    Task ExecuteAsync(CallbackQuery query, string data);
}
