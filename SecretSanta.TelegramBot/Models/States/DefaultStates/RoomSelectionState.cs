using SecretSanta.Shared.Enums;
using SecretSanta.Shared.Extensions;
using SecretSanta.TelegramBot.Models.States.Base;
using SecretSanta.TelegramBot.Models.States.Common;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.States.DefaultStates;

public class RoomSelectionState : SequentialStateBase
{
    public RoomSelectionState(
        IState parrent,
        ServicesContext services)
        : base(StatesList.RoomSelection, parrent, services)
    {
        States[StatesList.EnterRoomAlias] = EnterValueState.NewRoomAlias(
            this, services, ProcessMessage);
    }

    protected override IState FirstState => States[StatesList.EnterRoomAlias];

    public override async Task<bool> ProcessMessage(Chat chat, MessageContext context)
    {
        var telegramUserId = context.BotUser.TelegramUserId;
        var roomId = KeyboardUtil.ParseRoomIdFromAlias(
            context.State.Arguments[StateArgsList.RoomAlias]);
        var room = roomId is { }
            ? await Services.Database.Rooms.GetByIdAsync(roomId.Value)
            : null;

        if (room is null || !room.HasParticipant(telegramUserId))
        {
            await Services.Notifications.SendStagedMessage(
                chat.Id, Services.Localizer.Messages.ErrRoomDoesntExist);
            await SendWelcomeMessage(chat, context);
        }
        else
        {
            await Services.Database.BotUsers.EnterRoomAsync(context.BotUser, room);
            await Services.GlobalHandler.ResetStateAsync(chat, telegramUserId);
        }

        return true;
    }
}
