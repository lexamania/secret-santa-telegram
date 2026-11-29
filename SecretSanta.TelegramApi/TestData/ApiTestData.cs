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
            true,
            true),
        new(
            Guid.Parse("a4dd2b11-b0b8-4717-9c0a-f6af6b0bd203"),
            "Friends",
            string.Empty,
            4,
            false,
            false),
        new(
            Guid.Parse("a4dd2b11-b0b8-4717-9c0a-f6af6b0bd204"),
            "Soul mates",
            "Bring a thoughtful gift and enjoy the evening together.",
            3,
            false,
            true)
    ];

    public static IReadOnlyList<RoomListItem> GetRooms() => Rooms;

    public static RoomDetails? GetRoom(Guid roomId)
    {
        var room = Rooms.FirstOrDefault(candidate => candidate.Id == roomId);
        if (room is null)
        {
            return null;
        }

        var participants = Enumerable.Range(1, room.ParticipantCount)
            .Select(index => new RoomParticipant($"Participant {index}", index == 1))
            .ToList();

        return new RoomDetails(
            room.Id,
            room.Title,
            room.Description,
            room.IsAdmin,
            room.DrawStarted,
            participants
                .Select((participant, index) => participant with { IsMe = index == 0 })
                .ToList(),
            new RoomProfile(
                "Participant 1",
                "sample_user",
                [new RoomWish("A cozy holiday sweater", [])]),
            room.DrawStarted
                ? new RoomProfile(
                    "Participant 2",
                    "sample_friend",
                    [new RoomWish("A good book for winter evenings", [])])
                : null,
            false);
    }
}
