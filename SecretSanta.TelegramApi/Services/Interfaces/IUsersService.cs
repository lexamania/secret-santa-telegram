using SecretSanta.TelegramApi.Models;

namespace SecretSanta.TelegramApi.Services.Interfaces;

public interface IUsersService
{
    Task<ServiceResult<UserSession>> RegisterSession(
        TelegramUser telegramUser,
        CancellationToken cancellationToken);

    Task<ServiceResult<string>> UpdateLanguage(
        TelegramUser telegramUser,
        string telegramLanguage,
        CancellationToken cancellationToken);
}
