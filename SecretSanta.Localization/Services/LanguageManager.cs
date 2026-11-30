namespace SecretSanta.Localization.Services;

public static class LanguageManager
{
    public const string Default = "uk";

    public static IReadOnlyList<SupportedLanguage> Languages { get; } = [
        new("uk", "Українська"),
        new("en", "English"),
        new("ru", "Русский")
    ];

    public static IReadOnlyCollection<string> Supported { get; } =
        Languages.Select(language => language.Code).ToArray();

    public static string GetSupportedLanguage(string? languageCode)
    {
        var language = ConvertLanguageToSystem(languageCode);
        return language is not null && Supported.Contains(language)
            ? language
            : Default;
    }

    public static string? ConvertLanguageToSystem(string? tgLanguageCode)
    {
        if (string.IsNullOrWhiteSpace(tgLanguageCode))
        {
            return null;
        }

        var language = tgLanguageCode
            .Split('-', 2, StringSplitOptions.TrimEntries)[0]
            .ToLowerInvariant();

        return string.IsNullOrWhiteSpace(language) ? null : language;
    }
}

public sealed record SupportedLanguage(string Code, string Name);
