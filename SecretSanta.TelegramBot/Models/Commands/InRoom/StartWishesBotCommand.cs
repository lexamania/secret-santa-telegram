using SecretSanta.TelegramBot.Enums;
using SecretSanta.Shared.Enums;
using SecretSanta.TelegramBot.Models.Commands.Base;
using SecretSanta.TelegramBot.Models.States.InRoomStates;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.Commands.InRoom;

public class StartWishesBotCommand(WishAddingState addWishesState)
    : BotCommandBase(BotCommandsList.AddWishes)
{
    public override Task Execute(Chat chat, MessageContext context)
        => addWishesState.StartState(chat, context);
}
