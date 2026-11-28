using SecretSanta.TelegramApi.Models;

namespace SecretSanta.TelegramApi.TestData;

public static class ApiTestData
{
    private static readonly IReadOnlyList<RoomListItem> Rooms =
    [
        new(
            Guid.Parse("a4dd2b11-b0b8-4717-9c0a-f6af6b0bd201"),
            "Office Secret Santa",
            "A little holiday surprise for the whole team.",
            12,
            true,
            false),
        new(
            Guid.Parse("a4dd2b11-b0b8-4717-9c0a-f6af6b0bd202"),
            "Family Gift Exchange",
            "Bring a thoughtful gift and enjoy the evening together.",
            6,
            false,
            true),
        new(
            Guid.Parse("a4dd2b11-b0b8-4717-9c0a-f6af6b0bd203"),
            "Friends",
            string.Empty,
            3,
            false,
            false)
    ];

    public static IReadOnlyList<RoomListItem> GetRooms() => Rooms;
}
