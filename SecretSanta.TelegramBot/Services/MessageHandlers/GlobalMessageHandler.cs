using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using SecretSanta.TelegramBot.Attributes;
using SecretSanta.Shared.Enums;
using SecretSanta.Shared.Extensions;
using SecretSanta.Shared.Models;
using SecretSanta.TelegramBot.Models.States;
using SecretSanta.Shared.Storage.Entities;

using Telegram.Bot.Types;
using SecretSanta.Shared.Storage.Interfaces;

namespace SecretSanta.TelegramBot.Services.MessageHandlers;

[RequiredService(InjectionType.Singleton)]
public class GlobalMessageHandler(
    IServiceProvider provider,
    ISantaDatabase database,
    TelegramBotService telegramBot,
    ILogger<GlobalMessageHandler> logger)
{
    private readonly Lazy<GlobalState> _globalState = new(() =>
        new(provider.GetRequiredService<ServicesContext>()));

    public GlobalState GlobalState => _globalState.Value;

    public async Task UpdateCommandsAsync(
        Chat chat,
        long telegramUserId,
        string languageCode,
        CancellationToken cancellationToken = default)
    {
        var botUser = await database.BotUsers.GetOrCreateAsync(
            telegramUserId,
            cancellationToken);
        var state = await ReadStateAsync(botUser);
        var activeState = GlobalState.GetMessageState(state.States);
        var commands = GlobalState.ReadOnlyCommands.Values
            .Concat(activeState.ReadOnlyCommands.Values)
            .Where(command => command.HasAccess(botUser.IsAdmin()))
            .DistinctBy(command => command.Command)
            .ToArray();

        await telegramBot.UpdateCommandsAsync(
            chat,
            botUser.TelegramUserId,
            commands,
            languageCode,
            cancellationToken);
    }

    public async Task<bool> HandleMessage(Message msg, BotUserEntity botUser)
    {
        var state = await ReadStateAsync(botUser);
        var userContext = new MessageContext(msg, botUser, state);
        return await GlobalState.ProcessMessage(msg.Chat, userContext);
    }

    public async Task ResetStateAsync(
        Chat chat,
        long telegramUserId,
        bool sendWelcomeMessage = true,
        CancellationToken cancellationToken = default)
    {
        var botUser = await database.BotUsers.GetOrCreateAsync(
            telegramUserId,
            cancellationToken);

        await ValidateSelectedRoom(botUser);

        await database.BotUsers.ClearStateAsync(botUser, cancellationToken);

        if (!sendWelcomeMessage)
            return;

        var userContext = new MessageContext(
            new() { Chat = chat },
            botUser,
            CreateMenuState(botUser));
        await GlobalState.SendWelcomeMessage(chat, userContext);
    }

    private async Task<StateModel> ReadStateAsync(BotUserEntity botUser)
    {
        await ValidateSelectedRoom(botUser);

        if (botUser.CurrentState is not null)
        {
            if (StateModel.TryBuild(botUser.CurrentState, out var state)
                && GlobalState.IsValidStatePath(state.States))
            {
                return state;
            }

            logger.LogWarning(
                "Resetting invalid saved state for Telegram user {TelegramUserId}.",
                botUser.TelegramUserId);

            await database.BotUsers.ClearStateAsync(botUser);
        }

        return CreateMenuState(botUser);
    }

    private static StateModel CreateMenuState(BotUserEntity user)
        => new()
        {
            States = [
                user.SelectedRoom is null
                    ? StatesList.Default
                    : StatesList.InRoom
            ]
        };

    private Task ValidateSelectedRoom(BotUserEntity botUser)
    {
        return botUser.SelectedRoom is { } room && !room.HasParticipant(botUser.TelegramUserId)
            ? database.BotUsers.ExitRoomAsync(botUser)
            : Task.CompletedTask;
    }
}
