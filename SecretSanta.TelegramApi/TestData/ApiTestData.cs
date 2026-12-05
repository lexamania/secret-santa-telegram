using SecretSanta.TelegramApi.Models;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.Shared.Utils;

namespace SecretSanta.TelegramApi.TestData;

public static class ApiTestData
{
    public enum StartSantaResult
    {
        Started,
        NotFound,
        AlreadyStarted,
        NotEnoughParticipants,
        NoValidAssignment
    }

    public enum RemoveParticipantResult
    {
        Removed,
        NotFound,
        DrawStarted,
        AdministratorCannotBeRemoved
    }

    private static readonly List<RoomListItem> Rooms =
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

    private static readonly Dictionary<Guid, RoomDetails> CreatedRoomDetails = [];
    private static readonly Lock RoomsLock = new();

    public static readonly TelegramUser TelegramUser = new(
        1,
        "Test",
        null,
        "test_user",
        null,
        false,
        null
    );

    public static IReadOnlyList<RoomListItem> GetRooms()
    {
        lock (RoomsLock)
        {
            return Rooms.ToArray();
        }
    }

    public static RoomListItem CreateRoom(string title, string description, string adminName)
    {
        var room = new RoomListItem(Guid.NewGuid(), title, description, 1, true, false);
        lock (RoomsLock)
        {
            Rooms.Add(room);
            CreatedRoomDetails.Add(
                room.Id,
                new RoomDetails(
                    room.Id,
                    room.Title,
                    room.Description,
                    true,
                    false,
                    [new RoomParticipant(adminName, true, true, 1)],
                    [],
                    new RoomProfile(adminName, null, []),
                    null,
                    true));
        }

        return room;
    }

    public static bool DeleteRoom(Guid roomId)
    {
        lock (RoomsLock)
        {
            if (!Rooms.Any(room => room.Id == roomId && room.IsAdmin))
            {
                return false;
            }

            CreatedRoomDetails.Remove(roomId);
            return Rooms.RemoveAll(room => room.Id == roomId) > 0;
        }
    }

    public static bool UpdateRoom(Guid roomId, string title, string description)
    {
        lock (RoomsLock)
        {
            var roomIndex = Rooms.FindIndex(room => room.Id == roomId && room.IsAdmin);
            if (roomIndex < 0)
            {
                return false;
            }

            var room = Rooms[roomIndex] with { Title = title, Description = description };
            Rooms[roomIndex] = room;
            if (CreatedRoomDetails.TryGetValue(roomId, out var details))
            {
                CreatedRoomDetails[roomId] = details with
                {
                    Title = title,
                    Description = description
                };
            }

            return true;
        }
    }

    public static bool AddExcludedPair(Guid roomId, long firstParticipantId, long secondParticipantId)
    {
        lock (RoomsLock)
        {
            var room = GetRoomCore(roomId);
            if (room is null || !room.IsAdmin || room.DrawStarted
                || firstParticipantId == secondParticipantId
                || !room.Participants.Any(participant => participant.TelegramUserId == firstParticipantId)
                || !room.Participants.Any(participant => participant.TelegramUserId == secondParticipantId)
                || room.ExcludedPairs.Any(pair => pair.FirstParticipantId == firstParticipantId
                    && pair.SecondParticipantId == secondParticipantId
                    || pair.FirstParticipantId == secondParticipantId
                    && pair.SecondParticipantId == firstParticipantId))
            {
                return false;
            }

            CreatedRoomDetails[roomId] = room with
            {
                ExcludedPairs = room.ExcludedPairs
                    .Append(new RoomExcludedPair(
                        firstParticipantId,
                        room.Participants.First(participant =>
                            participant.TelegramUserId == firstParticipantId).Name,
                        secondParticipantId,
                        room.Participants.First(participant =>
                            participant.TelegramUserId == secondParticipantId).Name))
                    .ToArray()
            };
            return true;
        }
    }

    public static bool RemoveExcludedPair(Guid roomId, long firstParticipantId, long secondParticipantId)
    {
        lock (RoomsLock)
        {
            var room = GetRoomCore(roomId);
            if (room is null || !room.IsAdmin || room.DrawStarted)
            {
                return false;
            }

            var excludedPairs = room.ExcludedPairs
                .Where(pair => !(pair.FirstParticipantId == firstParticipantId
                    && pair.SecondParticipantId == secondParticipantId)
                    && !(pair.FirstParticipantId == secondParticipantId
                        && pair.SecondParticipantId == firstParticipantId))
                .ToArray();
            if (excludedPairs.Length == room.ExcludedPairs.Count)
            {
                return false;
            }

            CreatedRoomDetails[roomId] = room with { ExcludedPairs = excludedPairs };
            return true;
        }
    }

    public static RemoveParticipantResult RemoveParticipant(
        Guid roomId,
        long participantTelegramUserId)
    {
        lock (RoomsLock)
        {
            var roomListIndex = Rooms.FindIndex(room => room.Id == roomId && room.IsAdmin);
            var details = GetRoomCore(roomId);
            if (roomListIndex < 0 || details is null)
                return RemoveParticipantResult.NotFound;
            if (details.DrawStarted)
                return RemoveParticipantResult.DrawStarted;

            var participant = details.Participants.FirstOrDefault(candidate =>
                candidate.TelegramUserId == participantTelegramUserId);
            if (participant is null)
                return RemoveParticipantResult.NotFound;
            if (participant.IsAdmin)
                return RemoveParticipantResult.AdministratorCannotBeRemoved;

            CreatedRoomDetails[roomId] = details with
            {
                Participants = details.Participants
                    .Where(candidate => candidate.TelegramUserId != participantTelegramUserId)
                    .ToArray(),
                ExcludedPairs = details.ExcludedPairs
                    .Where(pair => pair.FirstParticipantId != participantTelegramUserId
                        && pair.SecondParticipantId != participantTelegramUserId)
                    .ToArray()
            };
            Rooms[roomListIndex] = Rooms[roomListIndex] with
            {
                ParticipantCount = details.Participants.Count - 1
            };
            return RemoveParticipantResult.Removed;
        }
    }

    public static StartSantaResult StartSanta(Guid roomId)
    {
        lock (RoomsLock)
        {
            var roomIndex = Rooms.FindIndex(room => room.Id == roomId && room.IsAdmin);
            if (roomIndex < 0)
            {
                return StartSantaResult.NotFound;
            }

            var room = Rooms[roomIndex];
            if (room.DrawStarted)
            {
                return StartSantaResult.AlreadyStarted;
            }

            if (room.ParticipantCount < 2)
            {
                return StartSantaResult.NotEnoughParticipants;
            }

            var details = GetRoomCore(roomId)!;
            var assignmentParticipants = details.Participants
                .Select(participant => new ParticipantEntity
                {
                    TelegramUserId = participant.TelegramUserId!.Value,
                    CustomName = participant.Name
                })
                .ToList();
            var excludedPairs = details.ExcludedPairs
                .Select(pair => new ExcludedPairEntity
                {
                    FirstParticipantTelegramUserId = pair.FirstParticipantId,
                    SecondParticipantTelegramUserId = pair.SecondParticipantId
                })
                .ToList();
            if (SecretSantaAssignment.TryCreate(assignmentParticipants, excludedPairs) is null)
            {
                return StartSantaResult.NoValidAssignment;
            }

            Rooms[roomIndex] = room with { DrawStarted = true };
            var target = details.Participants
                .Where(participant => !participant.IsMe)
                .Select(participant => new RoomProfile(participant.Name, null, []))
                .FirstOrDefault();
            CreatedRoomDetails[roomId] = details with
            {
                DrawStarted = true,
                MyTarget = target
            };
            return StartSantaResult.Started;
        }
    }

    public static bool AddWish(Guid roomId, string message)
    {
        lock (RoomsLock)
        {
            var room = GetRoomCore(roomId);
            if (room is null)
            {
                return false;
            }

            var wishes = room.Me.Wishes
                .Append(new RoomWish(message, []))
                .ToArray();
            CreatedRoomDetails[roomId] = room with
            {
                Me = room.Me with { Wishes = wishes }
            };
            return true;
        }
    }

    public static bool RemoveWish(Guid roomId, int wishIndex)
    {
        lock (RoomsLock)
        {
            var room = GetRoomCore(roomId);
            if (room is null || wishIndex < 0 || wishIndex >= room.Me.Wishes.Count)
            {
                return false;
            }

            var wishes = room.Me.Wishes
                .Where((_, index) => index != wishIndex)
                .ToArray();
            CreatedRoomDetails[roomId] = room with
            {
                Me = room.Me with { Wishes = wishes }
            };
            return true;
        }
    }

    public static RoomDetails? GetRoom(Guid roomId)
    {
        lock (RoomsLock)
        {
            return GetRoomCore(roomId);
        }
    }

    private static RoomDetails? GetRoomCore(Guid roomId)
    {
        if (CreatedRoomDetails.TryGetValue(roomId, out var createdRoom))
        {
            return createdRoom;
        }

        var room = Rooms.FirstOrDefault(candidate => candidate.Id == roomId);
        if (room is null)
        {
            return null;
        }

        var participants = Enumerable.Range(1, room.ParticipantCount)
            .Select(index => new RoomParticipant($"Participant {index}", index == 1, false, 10_000 + index))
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
            [],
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
