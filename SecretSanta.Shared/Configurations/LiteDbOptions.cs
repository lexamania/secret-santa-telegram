namespace SecretSanta.Shared.Configurations;

public sealed class LiteDbOptions
{
    public const string SectionName = "LiteDb";

    public static Action<LiteDbOptions> GetConfiguration(string rootPath) =>
        options => {
            if (!Validation(options))
                return;

            options.DatabasePath = Path.GetFullPath(
                options.DatabasePath,
                rootPath);
        };

    public const string ValidationError = "Configuration value 'LiteDb:DatabasePath' is required.";
    public static bool Validation(LiteDbOptions options)
        => !string.IsNullOrWhiteSpace(options.DatabasePath);

    public string DatabasePath { get; set; } = string.Empty;
}
