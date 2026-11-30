using SecretSanta.TelegramBot.Enums;
using SecretSanta.Shared.Enums;
using SecretSanta.Shared.Extensions;
using SecretSanta.TelegramBot.Models.Commands.General;
using SecretSanta.TelegramBot.Models.MessageStates.Base;
using SecretSanta.Shared.Storage.Entities;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.MessageStates.InRoomStates;

public class WishAddingState : MessageStateBase
{
    public WishAddingState(
        IMessageState parrent,
        ServicesContext services)
        : base(StatesList.AddWishes, parrent, services)
    {
        Commands[BotCommandsList.Stop] = new StopBotCommand(services);
    }

    public override Task SendWelcomeMessage(Chat chat, MessageContext context)
    {
        return Services.Notifications.SendStagedMessage(
            context.BotUser.TelegramUserId,
            Services.Localizer.Messages.UserAddWishes,
            KeyboardUtil.GetCommandsKeyboard(this)!);
    }

    public override async Task<bool> ProcessMessage(Chat chat, MessageContext context)
    {
        if (await Services.CustomHandler.HandleCommand(this, chat, context))
            return true;

        var room = context.BotUser.SelectedRoom!;
        var participant = room.GetParticipant(context.BotUser.TelegramUserId);

        switch (context.Message.Type)
        {
            case Messages.MessageType.Text:
                participant.Wishes.Add(new() { Message = context.Message.TextMsg!.Text });
                await FinalizeWishAdding(room, context);
                break;
            case Messages.MessageType.Image:
                var imageObj = context.Message.ImageMsg!;
                var lastWish = participant.Wishes.LastOrDefault();

                if (imageObj.Text is null
                    && lastWish is not null
                    && lastWish.ImageIds.Count > 0)
                {
                    lastWish.ImageIds.Add(imageObj.ImageId);
                }
                else
                {
                    var wish = new ParticipantWishEntity()
                    {
                        Message = imageObj.Text,
                        ImageIds = [imageObj.ImageId]
                    };
                    participant.Wishes.Add(wish);
                }

                await FinalizeWishAdding(room, context);
                break;
            default:
                await Services.Notifications.SendWrongText(chat.Id);
                break;
        }

        return true;
    }

    private async Task FinalizeWishAdding(PartyRoomEntity room, MessageContext context)
    {
        await Services.Database.Rooms.UpdateAsync(room);
        await Services.Notifications.SendStagedMessage(
            context.BotUser.TelegramUserId,
            Services.Localizer.Messages.UserWishIsAdded);
    }
}
