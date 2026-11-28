namespace SecretSanta.TelegramApi.Models;

public sealed record RoomDetails(
    Guid Id,
    string Title,
    string Description,
    bool IsAdmin,
    bool DrawStarted,
    IReadOnlyList<RoomParticipant> Participants);

public sealed record RoomParticipant(
    string Name,
    bool IsAdmin);
