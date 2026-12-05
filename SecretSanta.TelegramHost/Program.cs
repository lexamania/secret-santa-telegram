using System.Globalization;

using Microsoft.Extensions.Options;

using SecretSanta.Localization.Services;
using SecretSanta.Shared.Configurations;
using SecretSanta.Shared.Storage;
using SecretSanta.Shared.Storage.Interfaces;
using SecretSanta.TelegramApi.Extensions;
using SecretSanta.TelegramBot.Extensions;

using Serilog;

CultureInfo.DefaultThreadCurrentCulture =
CultureInfo.DefaultThreadCurrentUICulture =
    CultureInfo.GetCultureInfo(LanguageManager.Default);

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        "logs/secret-santa-host-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate:
            "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} " +
            "[{Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Services.AddSerilog();

builder.Services
    .AddLocalization(options => options.ResourcesPath = "Resources")
    .AddSingleton<CultureSwitcher>();

builder.Services
    .AddOptions<TelegramBotOptions>()
    .Bind(builder.Configuration.GetSection(TelegramBotOptions.SectionName))
    .Validate(TelegramBotOptions.Validation, TelegramBotOptions.ValidationError)
    .ValidateOnStart();

builder.Services
    .AddOptions<LiteDbOptions>()
    .Bind(builder.Configuration.GetSection(LiteDbOptions.SectionName))
    .Configure(LiteDbOptions.GetConfiguration(builder.Environment.ContentRootPath))
    .Validate(LiteDbOptions.Validation, LiteDbOptions.ValidationError)
    .ValidateOnStart();

builder.Services.AddSingleton<ISantaDatabase>(provider =>
{
    var options = provider.GetRequiredService<IOptions<LiteDbOptions>>();
    return new LiteDbSantaDatabase(options.Value.DatabasePath);
});

builder.Services.AddTelegramApiServices(builder.Environment.IsDevelopment());
builder.Services.AddTelegramBotServices();

var app = builder.Build();
app.UseTelegramApi();

await app.RunAsync();
