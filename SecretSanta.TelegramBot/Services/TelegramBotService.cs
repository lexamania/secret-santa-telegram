using System.Collections.Concurrent;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

using SecretSanta.Shared.Configurations;
using SecretSanta.TelegramBot.Models.Commands.Base;
using SecretSanta.TelegramBot.Enums;
using SecretSanta.TelegramBot.Attributes;
using SecretSanta.TelegramBot.Services.Brokers;

using Telegram.Bot;
using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Services;

[RequiredService(InjectionType.Singleton)]
public class TelegramBotService(
    BotLocalizer localizer,
    IOptions<TelegramBotOptions> options,
    IHostApplicationLifetime applicationLifetime,
    IServiceProvider provider)
{
    private readonly ConcurrentDictionary<long, string> _registeredCommands = new();
    private readonly SemaphoreSlim _commandUpdateLock = new(1, 1);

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
        => Bot!.SetMyCommands(GetGlobalCommands(), cancellationToken: ct);

    public async Task UpdateCommandsAsync(
        Chat chat,
        long userId,
        IEnumerable<IBotCommand> commands,
        string languageCode,
        CancellationToken cancellationToken = default)
    {
        var telegramCommands = commands
            .DistinctBy(command => command.Command)
            .Select(command => new BotCommand
            {
                Command = command.Command,
                Description = BotCommandsList.Descriptions.Get(command.Command, localizer)!
            })
            .ToArray();
        var signature = $"{languageCode}:{string.Join(';', telegramCommands.Select(
            command => command.Command))}";
        var cacheKey = userId;

        await _commandUpdateLock.WaitAsync(cancellationToken);
        try
        {
            if (_registeredCommands.TryGetValue(cacheKey, out var currentSignature)
                && currentSignature == signature)
                return;

            var scope = BotCommandScope.Chat(chat.Id);

            await Bot!.SetMyCommands(
                telegramCommands,
                scope,
                cancellationToken: cancellationToken);
            _registeredCommands[cacheKey] = signature;
        }
        finally
        {
            _commandUpdateLock.Release();
        }
    }

    private BotCommand[] GetGlobalCommands() =>
    [
        new BotCommand
        {
            Command = BotCommandsList.Start,
            Description = BotCommandsList.Descriptions.Get(BotCommandsList.Start, localizer)!
        },
        new BotCommand
        {
            Command = BotCommandsList.Language,
            Description = BotCommandsList.Descriptions.Get(BotCommandsList.Language, localizer)!
        }
    ];
}
