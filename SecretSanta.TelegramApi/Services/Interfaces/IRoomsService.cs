using SecretSanta.TelegramApi.Models;

namespace SecretSanta.TelegramApi.Services.Interfaces;

public interface IRoomsService
{
    Task<ServiceResult<IReadOnlyList<RoomListItem>>> GetRoomsAsync(
        long telegramUserId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<RoomListItem>> CreateRoomAsync(
        long telegramUserId,
        string? title,
        string? description,
        string? adminName,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<RoomSearchItem>> SearchRoomAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<RoomDetails>> GetRoomAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> JoinRoomAsync(
        Guid roomId,
        long telegramUserId,
        string name,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> AddExcludedPairAsync(
        Guid roomId,
        long telegramUserId,
        long firstParticipantId,
        long secondParticipantId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveExcludedPairAsync(
        Guid roomId,
        long telegramUserId,
        long firstParticipantId,
        long secondParticipantId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveParticipantAsync(
        Guid roomId,
        long telegramUserId,
        long participantTelegramUserId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> UpdateRoomAsync(
        Guid roomId,
        long telegramUserId,
        string? title,
        string? description,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteRoomAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> StartSantaAsync(
        Guid roomId,
        long telegramUserId,
        string? language,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> AddWishAsync(
        Guid roomId,
        long telegramUserId,
        string? message,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> AddImageWishAsync(
        Guid roomId,
        long telegramUserId,
        IReadOnlyList<(Stream Image, string FileName)> images,
        string? message,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveWishAsync(
        Guid roomId,
        long telegramUserId,
        int wishIndex,
        CancellationToken cancellationToken = default);
}
