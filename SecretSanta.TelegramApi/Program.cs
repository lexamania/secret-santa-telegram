using Microsoft.Extensions.Options;

using SecretSanta.Localization.Services;
using SecretSanta.Shared.Configurations;
using SecretSanta.Shared.Storage;
using SecretSanta.Shared.Storage.Interfaces;
using SecretSanta.TelegramApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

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

builder.Services.AddTelegramApiServices();

var app = builder.Build();
app.UseTelegramApi();
app.Run();
