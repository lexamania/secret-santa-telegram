using SecretSanta.Shared.Enums;
using SecretSanta.TelegramBot.Models.States.Base;
using SecretSanta.TelegramBot.Models.States.Common;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.States.DefaultStates;

public class RoomCreationState : SequentialStateBase
{
    public RoomCreationState(
        IState parrent,
        ServicesContext services)
        : base(StatesList.RoomCreation, parrent, services)
    {
        var enterNameState = EnterValueState.NewUsername(
            this, services, ProcessMessage);
        var enterDescriptionState = EnterValueState.NewDiscription(
            this, services, enterNameState.StartState);
        var enterTitleState = EnterValueState.NewTitle(
            this, services, enterDescriptionState.StartState);

        States[enterTitleState.Title] = enterTitleState;
        States[enterDescriptionState.Title] = enterDescriptionState;
        States[enterNameState.Title] = enterNameState;
    }

    protected override IState FirstState => States[StatesList.EnterTitle];

    public override async Task<bool> ProcessMessage(Chat chat, MessageContext context)
    {
        var telegramUserId = context.BotUser.TelegramUserId;
        var title = context.State.Arguments[StateArgsList.Title];
        var description = context.State.Arguments[StateArgsList.Description];
        var adminName = context.State.Arguments[StateArgsList.Name];

        var room = await Services.Database.Rooms.CreateAsync(
            telegramUserId,
            title,
            description,
            adminName);

        var message = Services.MessageBuilder.BuildRoomCreated(room.Id);
        await Services.Notifications.SendMessage(telegramUserId, message);

        await Services.Database.BotUsers.EnterRoomAsync(context.BotUser, room);
        await Services.GlobalHandler.ResetStateAsync(chat, telegramUserId);

        return true;
    }
}
