using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

using SecretSanta.Localization.Localizers;
using SecretSanta.Localization.Services;
using SecretSanta.Shared.Configurations;
using SecretSanta.Shared.Storage;
using SecretSanta.Shared.Storage.Interfaces;
using SecretSanta.TelegramApi.Endpoints;
using SecretSanta.TelegramApi.Extensions;
using SecretSanta.TelegramApi.Middleware;
using Telegram.Bot;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddLocalization(options => options.ResourcesPath = "Resources")
    .AddSingleton<CultureSwitcher>()
    .AddSingleton<WebAppLocalizer>();

builder.Services
    .AddOptions<TelegramBotOptions>()
    .Bind(builder.Configuration.GetSection(TelegramBotOptions.SectionName))
    .Validate(TelegramBotOptions.Validation, TelegramBotOptions.ValidationError)
    .ValidateOnStart();

builder.Services.AddSingleton<ITelegramBotClient>(provider =>
{
    var options = provider.GetRequiredService<IOptions<TelegramBotOptions>>();
    return new TelegramBotClient(options.Value.Token);
});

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

var app = builder.Build();
var webRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot");
var webRootProvider = new PhysicalFileProvider(webRootPath);

app.UseDefaultFiles(new DefaultFilesOptions
{
    FileProvider = webRootProvider
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = webRootProvider
});

if (app.Environment.IsDevelopment())
{
    app.UseTestEndpoints();
}
else
{
    app.UseMiddleware<TelegramInitDataMiddleware>();
    app.UseEndpoints();
}

app.Run();
