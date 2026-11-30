using SecretSanta.Localization.Services;
using SecretSanta.Shared.Models;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.TelegramBot.Models.MessageStates.Base;
using SecretSanta.TelegramBot.Models.Queries;

using Telegram.Bot.Types.ReplyMarkups;

namespace SecretSanta.TelegramBot.Utils;

public static class ButtonUtil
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
}
