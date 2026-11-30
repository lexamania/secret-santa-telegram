using SecretSanta.Localization.Services;
using SecretSanta.Shared.Models;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.TelegramBot.Models.MessageStates.Base;
using SecretSanta.TelegramBot.Models.Queries;

using System.Text;
using Telegram.Bot.Types.ReplyMarkups;

namespace SecretSanta.TelegramBot.Utils;

public static class KeyboardUtil
{
    public static string GenerateRoomButton(PartyRoomEntity room)
        => $"{room.Title} {room.Id}";

    public static string[] ParseButtonMessage(string text)
        => [.. text.Split().Where(x => x.Length > 0)];

    public static RoomId? ParseRoomIdFromAlias(string roomAlias)
    {
        var roomId = ParseButtonMessage(roomAlias).LastOrDefault();
        return RoomId.TryParse(roomId, out var parsedRoomId)
            ? parsedRoomId
            : null;
    }

    public static string[] GetCommandsKeyboard(IMessageState state)
        => [.. state.ReadOnlyCommands.Keys];

    public static string[] GetRoomsKeyboard(IEnumerable<PartyRoomEntity> rooms)
        => rooms
            .Select(GenerateRoomButton)
            .ToArray()!;

    public static InlineKeyboardMarkup GetLanguagesKeyboard(string? selectedLanguage)
        => new(LanguageManager.Languages.Select(language =>
            new[]
            {
                InlineKeyboardButton.WithCallbackData(
                    language.Code == selectedLanguage
                        ? $"✓ {language.Name}"
                        : language.Name,
                    $"{LanguageQuery.Query}{language.Code}")
            }));

    public static InlineKeyboardMarkup GetDeleteRoomsKeyboard(IEnumerable<PartyRoomEntity> rooms)
        => new(rooms.Select(room =>
            new[]
            {
                InlineKeyboardButton.WithCallbackData(
                    TruncateButtonText(room.Title),
                    $"{DeleteRoomQuery.Query}{DeleteRoomQuery.Select}{room.Id}")
            }));

    public static InlineKeyboardMarkup GetDeleteRoomConfirmationKeyboard(
        RoomId roomId,
        string deleteText,
        string cancelText)
        => new([
            [
                InlineKeyboardButton.WithCallbackData(
                    deleteText,
                    $"{DeleteRoomQuery.Query}{DeleteRoomQuery.Confirmation}{roomId}"),
                InlineKeyboardButton.WithCallbackData(
                    cancelText,
                    $"{DeleteRoomQuery.Query}{DeleteRoomQuery.Cancel}")
            ]
        ]);

    private static string TruncateButtonText(string text)
    {
        var runes = text.EnumerateRunes().Take(65).ToArray();
        if (runes.Length <= 64)
        {
            return text;
        }

        var result = new StringBuilder();
        foreach (var rune in runes.Take(63))
        {
            result.Append(rune);
        }

        result.Append("…");
        return result.ToString();
    }
}
