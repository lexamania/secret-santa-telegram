using SecretSanta.TelegramBot.Enums;
using SecretSanta.Shared.Enums;
using SecretSanta.TelegramBot.Models.Commands.Default;
using SecretSanta.TelegramBot.Models.Commands.General;
using SecretSanta.TelegramBot.Models.MessageStates.Base;
using SecretSanta.TelegramBot.Models.MessageStates.DefaultStates;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.MessageStates;

public class DefaultState : MessageStateBase
{
    public DefaultState(ServicesContext services)
        : base(StatesList.Default, null, services)
    {
        var selectRoomState = new RoomSelectionState(this, services);
        var createRoomState = new RoomCreationState(this, services);
        var inRoomRegistrationState = new InRoomRegistrationState(this, services);

        States[createRoomState.Title] = createRoomState;
        States[selectRoomState.Title] = selectRoomState;
        States[inRoomRegistrationState.Title] = inRoomRegistrationState;

        Commands[BotCommandsList.Help] = new HelpBotCommand(services, this);
        Commands[BotCommandsList.ShowRooms] = new ShowRoomsBotCommand(services);
        Commands[BotCommandsList.CreateRoom] = new CreateRoomBotCommand(createRoomState);
        Commands[BotCommandsList.DeleteRoom] = new DeleteRoomBotCommand(services);
    }

    public override Task SendWelcomeMessage(Chat chat, MessageContext context)
        => Commands[BotCommandsList.Help].Execute(chat, context);

    public override Task<bool> ProcessMessage(Chat chat, MessageContext context)
        => Services.CustomHandler.HandleCommand(this, chat, context);
}
