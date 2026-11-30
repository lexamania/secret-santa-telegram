using System.Globalization;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

using SecretSanta.Shared.Configurations;
using SecretSanta.TelegramBot.Services;
using SecretSanta.Shared.Storage;

using Serilog;
using SecretSanta.Localization.Services;
using SecretSanta.Shared.Storage.Interfaces;

CultureInfo.DefaultThreadCurrentCulture =
CultureInfo.DefaultThreadCurrentUICulture =
    CultureInfo.GetCultureInfo(LanguageManager.Default);

var builder = Host.CreateApplicationBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        "logs/secret-santa-bot-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate:
            "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} " +
            "[{Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Services.AddSerilog();

builder.Services
    .AddLocalization(options => options.ResourcesPath = "Resources")
    .AddSingleton<CultureSwitcher>()
    .AddSingleton<BotLocalizer>();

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

builder.Services.AddRequiredServices();

builder.Services.AddHostedService<HostedService>();

using var app = builder.Build();

await app.RunAsync();
