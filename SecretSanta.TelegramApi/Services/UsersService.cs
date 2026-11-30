using SecretSanta.Localization.Services;
using SecretSanta.Shared.Storage;
using SecretSanta.TelegramApi.Models;

namespace SecretSanta.TelegramApi.Services;

public class UsersService(ISantaDatabase database)
{
    public async Task<ServiceResult<UserSession>> RegisterSession(
        TelegramUser telegramUser,
        CancellationToken cancellationToken)
    {
        var user = await database.Users.GetOrCreateAsync(
            telegramUser.Id,
            telegramUser.Username,
            telegramUser.LanguageCode,
            cancellationToken);

        var language = LanguageManager.GetSupportedLanguage(user.PrefferedLanguage);

        return ServiceResult<UserSession>.Success(new(true, language));
    }

    public async Task<ServiceResult<string>> UpdateLanguage(
        TelegramUser telegramUser,
        string telegramLanguage,
        CancellationToken cancellationToken)
    {
        var language = LanguageManager.ConvertLanguageToSystem(telegramLanguage);
        if (language is null || !LanguageManager.Supported.Contains(language))
        {
            return ServiceResult<string>.Invalid("Unsupported language.");
        }

        var user = await database.Users.GetOrCreateAsync(
            telegramUser.Id,
            telegramUser.Username,
            cancellationToken: cancellationToken);
        user.PrefferedLanguage = language;
        await database.Users.UpdateAsync(user, cancellationToken);

        return ServiceResult<string>.Success(language);
    }
}
