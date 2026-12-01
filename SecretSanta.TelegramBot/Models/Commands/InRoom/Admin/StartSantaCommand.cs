using SecretSanta.TelegramBot.Enums;
using SecretSanta.Shared.Extensions;
using SecretSanta.TelegramBot.Models.Commands.Base;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.Shared.Utils;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.Commands.InRoom.Admin;

public class StartSantaCommand(ServicesContext services)
    : BotCommandBase(
        BotCommandsList.StartSanta,
        access: AccessRights.Admin)
{
    public override async Task Execute(Chat chat, MessageContext context)
    {
        var room = context.BotUser.SelectedRoom!;

        if (!context.BotUser.IsAdmin())
        {
            await services.Notifications.SendNeedAdminRights(chat.Id);
            return;
        }

        if (room.SantaPlayed)
        {
            await services.Notifications.SendMessage(
                chat.Id, services.Localizer.Messages.ErrSantaWasPlayed);
            return;
        }

        var participants = room.Participants;
        if (participants.Count < 2)
        {
            await services.Notifications.SendMessage(
                chat.Id, services.Localizer.Messages.ErrSantaNotEnoughParticipants);
            return;
        }

        var targets = SecretSantaAssignment.TryCreate(room.Participants, room.ExcludedPairs);
        if (targets is null)
        {
            await services.Notifications.SendMessage(
                chat.Id, services.Localizer.Messages.ErrSantaNoValidAssignment);
            return;
        }

        for (var index = 0; index < room.Participants.Count; index++)
            room.Participants[index].TargetUserId = targets[index];

        room.SantaPlayed = true;
        await services.Database.Rooms.UpdateAsync(room);

        await NotifyEveryoneTheirTarget(room);
    }

    private Task NotifyEveryoneTheirTarget(PartyRoomEntity room)
    {
        var tasks = new List<Task>();

        foreach (var p in room.Participants)
        {
            var target = room.GetParticipant(p.TargetUserId!.Value);
            var message = services.MessageBuilder.BuildSantaFinished(room, target);
            tasks.Add(services.Notifications.SendStagedMessage(p.TelegramUserId, message));
        }

        return Task.WhenAll(tasks);
    }
}
