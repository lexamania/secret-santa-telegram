using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.States.Base;

public abstract class SequentialStateBase(
    string title,
    IState? parrent,
    ServicesContext services)
    : StateBase(title, parrent, services)
{
    protected abstract IState FirstState { get; }

    public sealed override Task PrepareState(MessageContext context)
        => FirstState.PrepareState(context);

    public sealed override Task SendWelcomeMessage(Chat chat, MessageContext context)
        => FirstState.SendWelcomeMessage(chat, context);

}
