namespace SecretSanta.Shared.Configurations;

public sealed class TelegramBotOptions
{
    public const string SectionName = "TelegramBot";

    public const string ValidationError = "Configuration value 'TelegramBot:Token' is required.";
    public static bool Validation(TelegramBotOptions options)
        => !string.IsNullOrWhiteSpace(options.Token);

    public string Token { get; set; } = string.Empty;
}
