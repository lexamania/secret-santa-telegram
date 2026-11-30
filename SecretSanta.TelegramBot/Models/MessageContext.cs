using SecretSanta.Shared.Models;
using SecretSanta.TelegramBot.Models.Messages;
using SecretSanta.Shared.Storage.Entities;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models;

public class MessageContext(
    Message msg,
    BotUserEntity botUser,
    StateModel state)
{
    public BotUserEntity BotUser { get; } = botUser;
    public StateModel State { get; } = state;
    public MessageModel Message { get; } = MessageModel.Build(msg);
}
