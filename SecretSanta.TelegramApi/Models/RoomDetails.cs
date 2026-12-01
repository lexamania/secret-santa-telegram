namespace SecretSanta.TelegramApi.Models;

public sealed record RoomDetails(
    Guid Id,
    string Title,
    string Description,
    bool IsAdmin,
    bool DrawStarted,
    IReadOnlyList<RoomParticipant> Participants,
    IReadOnlyList<RoomExcludedPair> ExcludedPairs,
    RoomProfile Me,
    RoomProfile? MyTarget,
    bool CanManageWishes);

public sealed record RoomParticipant(
    string Name,
    bool IsAdmin,
    bool IsMe = false,
    long? TelegramUserId = null);

public sealed record RoomExcludedPair(
    long FirstParticipantId,
    string FirstParticipantName,
    long SecondParticipantId,
    string SecondParticipantName);

public sealed record RoomProfile(
    string Name,
    string? Username,
    IReadOnlyList<RoomWish> Wishes);

public sealed record RoomWish(
    string? Message,
    IReadOnlyList<string> ImageIds);
