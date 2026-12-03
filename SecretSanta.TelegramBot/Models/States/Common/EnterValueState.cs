using SecretSanta.TelegramBot.Enums;
using SecretSanta.TelegramBot.Models.Commands.General;
using SecretSanta.TelegramBot.Models.States.Base;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.States.Common;

public class EnterValueState : StateBase
{
    public delegate Task ProcessHandler(Chat chat, MessageContext context);
    public delegate string MessageReader();

    public EnterValueState(
        IState parrent,
        ServicesContext services,
        string title,
        string valueKey,
        MessageReader messageReader,
        ProcessHandler handler)
        : base(title, parrent, services)
    {
        _valueKey = valueKey;
        _messageReader = messageReader;
        _postProcess = handler;

        Commands[BotCommandsList.Stop] = new StopBotCommand(services);
    }

    private readonly string _valueKey;
    private readonly MessageReader _messageReader;
    private readonly ProcessHandler _postProcess;

    public override async Task SendWelcomeMessage(Chat chat, MessageContext context)
        => await Services.Notifications.SendStagedMessage(
            context.BotUser.TelegramUserId,
            _messageReader.Invoke(),
            KeyboardUtil.GetCommandsKeyboard(this));

    public override async Task<bool> ProcessMessage(Chat chat, MessageContext context)
    {
        if (await Services.CustomHandler.HandleCommand(this, chat, context))
            return true;

        if (context.Message.Type != Messages.MessageType.Text)
        {
            await Services.Notifications.SendWrongText(chat.Id);
            return true;
        }

        context.State.Arguments[_valueKey] = context.Message.TextMsg!.Text;
        await Services.Database.BotUsers.SetStateAsync(context.BotUser, context.State);

        await _postProcess.Invoke(chat, context);
        return true;
    }
}
