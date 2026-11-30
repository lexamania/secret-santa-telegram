using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

using SecretSanta.Shared.Configurations;
using SecretSanta.TelegramBot.Enums;
using SecretSanta.TelegramBot.Attributes;
using SecretSanta.TelegramBot.Services.Brokers;

using Telegram.Bot;
using Telegram.Bot.Types;
using SecretSanta.Localization.Services;

namespace SecretSanta.TelegramBot.Services;

[RequiredService(InjectionType.Singleton)]
public class TelegramBotService(
    CultureSwitcher cultureSwitcher,
    BotLocalizer localizer,
    IOptions<TelegramBotOptions> options,
    IHostApplicationLifetime applicationLifetime,
    IServiceProvider provider)
{
    public TelegramBotClient? Bot { get; private set; }
    public string? BotName { get; private set; }

    public async Task Initialize()
    {
        if (Bot is not null) return;

        var cancellationToken = applicationLifetime.ApplicationStopping;
        Bot = new TelegramBotClient(
            options.Value.Token,
            cancellationToken: cancellationToken);

        await RegisterDefaultAsync(cancellationToken);
        await RegisterAsync(cancellationToken);

        Bot.OnMessage += provider.GetRequiredService<MessageBroker>().OnMessage;
        Bot.OnUpdate += provider.GetRequiredService<QueryBroker>().OnUpdate;
        Bot.OnError += provider.GetRequiredService<ErrorBroker>().OnError;
    }

    public async Task VerifyBotInfo()
    {
        var botInfo = await Bot!.GetMe();
        BotName = botInfo.Username;
    }

    private Task RegisterDefaultAsync(CancellationToken ct)
        => Bot!.SetMyCommands(GetCommands(), cancellationToken: ct);

    private async Task RegisterAsync(CancellationToken ct)
    {
        foreach (var language in LanguageManager.Supported)
        {
            using (cultureSwitcher.UseCulture(language))
            {
                await Bot!.SetMyCommands(
                    GetCommands(),
                    languageCode: language,
                    cancellationToken: ct);
            }
        }
    }

    private BotCommand[] GetCommands() =>
    [
        new BotCommand
        {
            Command = BotCommandsList.Start,
            Description = BotCommandsList.Descriptions.Get(BotCommandsList.Start, localizer)!
        },
        new BotCommand
        {
            Command = BotCommandsList.Help,
            Description = BotCommandsList.Descriptions.Get(BotCommandsList.Help, localizer)!
        },
        new BotCommand
        {
            Command = BotCommandsList.Language,
            Description = BotCommandsList.Descriptions.Get(BotCommandsList.Language, localizer)!
        },
        new BotCommand
        {
            Command = BotCommandsList.Stop,
            Description = BotCommandsList.Descriptions.Get(BotCommandsList.Stop, localizer)!
        }
    ];
}
