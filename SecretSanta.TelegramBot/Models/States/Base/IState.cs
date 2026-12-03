using SecretSanta.TelegramBot.Models.Commands.Base;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.States.Base;

public interface IState
{
    public string Title { get; }
    public IState? Parrent { get; }
    public IReadOnlyDictionary<string, IBotCommand> ReadOnlyCommands { get; }
    public IReadOnlyDictionary<string, IState> ReadOnlyStates { get; }

    public Task PrepareState(MessageContext context);
    public Task SendWelcomeMessage(Chat chat, MessageContext context);
    public Task StartState(Chat chat, MessageContext context);
    public Task<bool> ProcessMessage(Chat chat, MessageContext context);
}
