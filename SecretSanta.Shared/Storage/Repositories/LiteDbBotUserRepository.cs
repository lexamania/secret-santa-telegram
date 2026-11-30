using LiteDB.Async;

using SecretSanta.Shared.Models;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.Shared.Storage.Interfaces;
using SecretSanta.Shared.Storage.Repositories.Base;

namespace SecretSanta.Shared.Storage.Repositories;

public sealed class LiteDbBotUserRepository(ILiteDatabaseAsync database)
    : LiteDbRepositoryBase<BotUserEntity>(database, "botUsers"), IBotUserRepository
{
    private ILiteCollectionAsync<BotUserEntity> UsersWithSelectedRoom
        => Collection.Include(user => user.SelectedRoom);

    public async Task<BotUserEntity> GetByIdAsync(
        long telegramUserId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await UsersWithSelectedRoom.FindByIdAsync(telegramUserId);
    }

    public async Task<BotUserEntity> GetOrCreateAsync(
        long telegramUserId,
        CancellationToken cancellationToken = default)
        => await LiteDbUnitOfWork.ExecuteAsync(
            Database,
            unitOfWork => unitOfWork.BotUsers.GetOrCreateInUnitOfWorkAsync(
                telegramUserId,
                cancellationToken),
            cancellationToken);

    internal async Task<BotUserEntity> GetOrCreateInUnitOfWorkAsync(
        long telegramUserId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await UsersWithSelectedRoom.FindByIdAsync(telegramUserId);

        if (user is null)
        {
            user = new BotUserEntity
            {
                TelegramUserId = telegramUserId
            };
            await Collection.InsertAsync(user);
        }

        return user;
    }

    public Task SetStateAsync(
        BotUserEntity user,
        StateModel state,
        CancellationToken cancellationToken = default)
    {
        user.CurrentState = state.ToString();
        return UpdateAsync(user, cancellationToken);
    }

    public Task ClearStateAsync(
        BotUserEntity user,
        CancellationToken cancellationToken = default)
    {
        user.CurrentState = null;
        return UpdateAsync(user, cancellationToken);
    }

    public Task EnterRoomAsync(
        BotUserEntity user,
        PartyRoomEntity room,
        CancellationToken cancellationToken = default)
    {
        user.SelectedRoom = room;
        user.CurrentState = null;
        return UpdateAsync(user, cancellationToken);
    }

    public Task ExitRoomAsync(
        BotUserEntity user,
        CancellationToken cancellationToken = default)
    {
        user.SelectedRoom = null;
        user.CurrentState = null;
        return UpdateAsync(user, cancellationToken);
    }

    private async Task UpdateAsync(
        BotUserEntity user,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!await Collection.UpdateAsync(user))
            throw new InvalidOperationException("The bot user record could not be updated.");
    }
}
