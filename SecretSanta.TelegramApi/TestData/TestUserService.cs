using SecretSanta.Localization.Services;
using SecretSanta.TelegramApi.Attributes;
using SecretSanta.TelegramApi.Models;
using SecretSanta.TelegramApi.Services.Interfaces;

namespace SecretSanta.TelegramApi.TestData;

[RequiredService(InjectionType.Singleton, typeof(IUsersService), ServiceEnvironment.Development)]
public sealed class TestUserService : IUsersService
{
    private static string s_testLanguage = LanguageManager.Default;

    public Task<ServiceResult<UserSession>> RegisterSession(
        TelegramUser telegramUser,
        CancellationToken cancellationToken)
        => Task.FromResult(ServiceResult<UserSession>.Success(new UserSession(true, s_testLanguage)));

    public Task<ServiceResult<string>> UpdateLanguage(
        TelegramUser telegramUser,
        string telegramLanguage,
        CancellationToken cancellationToken)
    {
        var language = LanguageManager.ConvertLanguageToSystem(telegramLanguage);
        if (language is null || !LanguageManager.Supported.Contains(language))
            return Task.FromResult(ServiceResult<string>.Invalid("Unsupported language."));

        s_testLanguage = language;
        return Task.FromResult(ServiceResult<string>.Success(language));
    }
}
