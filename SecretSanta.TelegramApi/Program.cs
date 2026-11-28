using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

using SecretSanta.Localization.Localizers;
using SecretSanta.Localization.Services;
using SecretSanta.Shared.Configurations;
using SecretSanta.Shared.Storage;
using SecretSanta.TelegramApi.Endpoints;
using SecretSanta.TelegramApi.Extensions;
using SecretSanta.TelegramApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddLocalization(options => options.ResourcesPath = "Resources")
    .AddSingleton<CultureSwitcher>()
    .AddSingleton<WebAppLocalizer>();

builder.Services
    .AddOptions<TelegramBotOptions>()
    .Bind(builder.Configuration.GetSection(TelegramBotOptions.SectionName))
    .Configure(options =>
    {
        options.DatabasePath = Path.GetFullPath(
            builder.Configuration["LiteDb:DatabasePath"] ?? "../SecretSanta.TelegramBot/data/secretsanta.db",
            builder.Environment.ContentRootPath);
    })
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.Token),
        "Configuration value 'TelegramBot:Token' is required.")
    .ValidateOnStart();

builder.Services.AddSingleton<ISantaDatabase>(serviceProvider =>
    new LiteDbSantaDatabase(
        serviceProvider.GetRequiredService<IOptions<TelegramBotOptions>>().Value.DatabasePath));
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
