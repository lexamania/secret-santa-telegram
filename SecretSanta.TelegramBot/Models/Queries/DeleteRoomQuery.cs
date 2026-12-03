using SecretSanta.Localization.Services;
using SecretSanta.Shared.Models;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.TelegramBot.Models.Queries.Base;

using Telegram.Bot.Types;

namespace SecretSanta.TelegramBot.Models.Queries;

public sealed class DeleteRoomQuery(
    ServicesContext services,
    CultureSwitcher cultureSwitcher)
    : IBotQuery
{
    public const string Query = "delete-room:";
    public const string Confirmation = "confirm:";
    public const string Select = "select:";
    public const string Cancel = "cancel";

    public async Task ExecuteAsync(CallbackQuery query, string data)
    {
        var user = await services.Database.Users.GetOrCreateAsync(
            query.From.Id,
            query.From.Username,
            query.From.LanguageCode);
        var telegramUserId = user.TelegramUserId;

        using (cultureSwitcher.UseCulture(
                    LanguageManager.GetSupportedLanguage(user.PrefferedLanguage)))
        {
            if (query.Message is not { } message)
            {
                await services.Notifications.AnswerCallbackQuery(
                    query.Id,
                    services.Localizer.Messages.ErrRoomDoesntExist);
                return;
            }

            if (data.StartsWith(Select, StringComparison.Ordinal))
            {
                await SelectRoomAsync(
                    query,
                    message,
                    telegramUserId,
                    data[Select.Length..]);
                return;
            }

            if (data.StartsWith(Confirmation, StringComparison.Ordinal))
            {
                await ConfirmDeletionAsync(
                    query,
                    message,
                    telegramUserId,
                    data[Confirmation.Length..]);
                return;
            }

            if (data == Cancel)
            {
                await services.Notifications.AnswerCallbackQuery(query.Id);
                await services.Notifications.EditMessage(
                    message.Chat.Id,
                    message.MessageId,
                    services.Localizer.Messages.RoomDeletionCancelled);
                return;
            }

            await AnswerRoomNotAvailable(query);
        }
    }

    private async Task SelectRoomAsync(
        CallbackQuery query,
        Message message,
        long telegramUserId,
        string roomIdValue)
    {
        var (successed, room) = await ValidateRoom(telegramUserId, roomIdValue);
        if (!successed)
        {
            await AnswerRoomNotAvailable(query);
            return;
        }

        await services.Notifications.AnswerCallbackQuery(query.Id);
        await services.Notifications.EditMessage(
            message.Chat.Id,
            message.MessageId,
            string.Format(
                services.Localizer.Messages.ConfirmRoomDeletion,
                room!.Title),
            KeyboardUtil.GetDeleteRoomConfirmationKeyboard(
                room.Id,
                services.Localizer.Buttons.Delete,
                services.Localizer.Buttons.Cancel));
    }

    private async Task ConfirmDeletionAsync(
        CallbackQuery query,
        Message message,
        long telegramUserId,
        string roomIdValue)
    {
        var (successed, room) = await ValidateRoom(telegramUserId, roomIdValue);
        if (!successed)
        {
            await AnswerRoomNotAvailable(query);
            return;
        }

        var deletedRoom = await services.Database.Rooms.DeleteAsync(room!.Id);
        await services.Notifications.AnswerCallbackQuery(query.Id);
        await services.Notifications.EditMessage(
            message.Chat.Id,
            message.MessageId,
            $"{deletedRoom.Title} {services.Localizer.Messages.RoomDeleted}");

        await Task.WhenAll(
            services.Notifications.NotifyEveryoneInRoom(
                telegramUserId,
                deletedRoom,
                services.MessageBuilder.BuildRoomDeleted(deletedRoom)),
            services.GlobalHandler.ResetStateAsync(
                message.Chat,
                telegramUserId));
    }

    private Task AnswerRoomNotAvailable(CallbackQuery query)
        => services.Notifications.AnswerCallbackQuery(
            query.Id,
            services.Localizer.Messages.ErrRoomDoesntExist);

    private async Task<(bool successed, PartyRoomEntity? result)> ValidateRoom(
        long telegramUserId,
        string roomIdValue)
    {
        if (!RoomId.TryParse(roomIdValue, out var roomId))
            return new(false, null);

        var room = await services.Database.Rooms.GetByIdAsync(roomId);
        if (room is null || room.AdminTelegramUserId != telegramUserId)
            return new(false, null);

        return new(true, room);
    }
}
