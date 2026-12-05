using SecretSanta.TelegramApi.Attributes;
using SecretSanta.TelegramApi.Models;
using SecretSanta.TelegramApi.Services.Interfaces;

namespace SecretSanta.TelegramApi.TestData;

[RequiredService(InjectionType.Singleton, typeof(IRoomsService), ServiceEnvironment.Development)]
public sealed class TestRoomService : IRoomsService
{
    public Task<ServiceResult<IReadOnlyList<RoomListItem>>> GetRoomsAsync(
        long telegramUserId,
        CancellationToken cancellationToken = default)
        => Task.FromResult(
            ServiceResult<IReadOnlyList<RoomListItem>>.Success(ApiTestData.GetRooms()));

    public Task<ServiceResult<RoomListItem>> CreateRoomAsync(
        long telegramUserId,
        string? title,
        string? description,
        string? adminName,
        CancellationToken cancellationToken = default)
    {
        if (title is not { Length: > 0 and <= 4096 }
            || description is not { Length: > 0 and <= 4096 }
            || adminName is not { Length: > 0 and <= 4096 })
            return Task.FromResult(ServiceResult<RoomListItem>.Invalid("Enter valid room details."));

        var room = ApiTestData.CreateRoom(title.Trim(), description.Trim(), adminName.Trim());
        return Task.FromResult(ServiceResult<RoomListItem>.Success(room));
    }

    public Task<ServiceResult<RoomSearchItem>> SearchRoomAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken = default)
    {
        var room = ApiTestData.GetRooms().FirstOrDefault(candidate => candidate.Id == roomId);
        return Task.FromResult(room is null
            ? ServiceResult<RoomSearchItem>.NotFound("Room not found.")
            : ServiceResult<RoomSearchItem>.Success(new RoomSearchItem(
                room.Id,
                room.Title,
                room.Description,
                room.ParticipantCount,
                room.IsAdmin,
                room.DrawStarted,
                true)));
    }

    public Task<ServiceResult<RoomDetails>> GetRoomAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken = default)
    {
        var room = ApiTestData.GetRoom(roomId);
        return Task.FromResult(room is null
            ? ServiceResult<RoomDetails>.NotFound("Room not found.")
            : ServiceResult<RoomDetails>.Success(room));
    }

    public Task<ServiceResult<bool>> JoinRoomAsync(
        Guid roomId,
        long telegramUserId,
        string name,
        CancellationToken cancellationToken = default)
        => Task.FromResult(ServiceResult<bool>.Success(true));

    public Task<ServiceResult<bool>> AddExcludedPairAsync(
        Guid roomId,
        long telegramUserId,
        long firstParticipantId,
        long secondParticipantId,
        CancellationToken cancellationToken = default)
        => Task.FromResult(ApiTestData.AddExcludedPair(roomId, firstParticipantId, secondParticipantId)
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.Invalid("The excluded pair could not be added."));

    public Task<ServiceResult<bool>> RemoveExcludedPairAsync(
        Guid roomId,
        long telegramUserId,
        long firstParticipantId,
        long secondParticipantId,
        CancellationToken cancellationToken = default)
        => Task.FromResult(ApiTestData.RemoveExcludedPair(roomId, firstParticipantId, secondParticipantId)
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.NotFound("Excluded pair not found."));

    public Task<ServiceResult<bool>> RemoveParticipantAsync(
        Guid roomId,
        long telegramUserId,
        long participantTelegramUserId,
        CancellationToken cancellationToken = default)
        => Task.FromResult(ApiTestData.RemoveParticipant(roomId, participantTelegramUserId) switch
        {
            ApiTestData.RemoveParticipantResult.Removed => ServiceResult<bool>.Success(true),
            ApiTestData.RemoveParticipantResult.DrawStarted => ServiceResult<bool>.Conflict("The draw has already started."),
            ApiTestData.RemoveParticipantResult.AdministratorCannotBeRemoved => ServiceResult<bool>.Invalid("The room administrator cannot be removed."),
            _ => ServiceResult<bool>.NotFound("Room or participant not found.")
        });

    public Task<ServiceResult<bool>> UpdateRoomAsync(
        Guid roomId,
        long telegramUserId,
        string? title,
        string? description,
        CancellationToken cancellationToken = default)
    {
        if (title is not { Length: > 0 and <= 4096 }
            || description is not { Length: > 0 and <= 4096 })
            return Task.FromResult(ServiceResult<bool>.Invalid("Enter valid room details."));

        return Task.FromResult(ApiTestData.UpdateRoom(roomId, title.Trim(), description.Trim())
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.NotFound("Room not found."));
    }

    public Task<ServiceResult<bool>> DeleteRoomAsync(
        Guid roomId,
        long telegramUserId,
        CancellationToken cancellationToken = default)
        => Task.FromResult(ApiTestData.DeleteRoom(roomId)
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.NotFound("Room not found."));

    public Task<ServiceResult<bool>> StartSantaAsync(
        Guid roomId,
        long telegramUserId,
        string? language,
        CancellationToken cancellationToken = default)
        => Task.FromResult(ApiTestData.StartSanta(roomId) switch
        {
            ApiTestData.StartSantaResult.Started => ServiceResult<bool>.Success(true),
            ApiTestData.StartSantaResult.AlreadyStarted => ServiceResult<bool>.Conflict("The draw has already started."),
            ApiTestData.StartSantaResult.NotEnoughParticipants => ServiceResult<bool>.Invalid("At least two participants are required."),
            ApiTestData.StartSantaResult.NoValidAssignment => ServiceResult<bool>.Invalid("No valid draw is possible with these exclusions."),
            _ => ServiceResult<bool>.NotFound("Room not found.")
        });

    public Task<ServiceResult<bool>> AddWishAsync(
        Guid roomId,
        long telegramUserId,
        string? message,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message))
            return Task.FromResult(ServiceResult<bool>.Invalid("Wish text is required."));

        return Task.FromResult(ApiTestData.AddWish(roomId, message.Trim())
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.NotFound("Room not found."));
    }

    public Task<ServiceResult<bool>> AddImageWishAsync(
        Guid roomId,
        long telegramUserId,
        IReadOnlyList<(Stream Image, string FileName)> images,
        string? message,
        CancellationToken cancellationToken = default)
    {
        if (images.Count is 0 or > 10)
            return Task.FromResult(ServiceResult<bool>.Invalid("Choose between 1 and 10 images."));

        return AddWishAsync(roomId, telegramUserId, message, cancellationToken);
    }

    public Task<ServiceResult<bool>> RemoveWishAsync(
        Guid roomId,
        long telegramUserId,
        int wishIndex,
        CancellationToken cancellationToken = default)
        => Task.FromResult(ApiTestData.RemoveWish(roomId, wishIndex)
            ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.NotFound("Wish not found."));
}
