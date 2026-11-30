using LiteDB.Async;

using SecretSanta.Localization.Services;
using SecretSanta.Shared.Storage.Entities;
using SecretSanta.Shared.Storage.Interfaces;
using SecretSanta.Shared.Storage.Repositories.Base;

namespace SecretSanta.Shared.Storage.Repositories;

public sealed class LiteDbUserRepository(ILiteDatabaseAsync database)
    : LiteDbRepositoryBase<UserEntity>(database, "users"), IUserRepository
{
    public async Task<UserEntity?> GetByIdAsync(
        long telegramUserId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await Collection.FindByIdAsync(telegramUserId);
    }

    public Task<UserEntity> GetOrCreateAsync(
        long telegramUserId,
        string? username,
        string? languageCode = null,
        CancellationToken cancellationToken = default)
        => LiteDbUnitOfWork.ExecuteAsync(
            Database,
            unitOfWork => unitOfWork.Users.GetOrCreateInUnitOfWorkAsync(
                telegramUserId,
                username,
                languageCode,
                cancellationToken),
            cancellationToken);

    internal async Task<UserEntity> GetOrCreateInUnitOfWorkAsync(
        long telegramUserId,
        string? username,
        string? language,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await Collection.FindByIdAsync(telegramUserId);
        var languageCode = LanguageManager.ConvertLanguageToSystem(language);

        if (user is null)
        {
            user = new UserEntity
            {
                TelegramUserId = telegramUserId,
                Username = username,
                PrefferedLanguage = languageCode
            };

            await Collection.InsertAsync(user);
        }
        else if (HasUsernameChanged(user, username) || HasLanguageAppear(user, language))
        {
            await UpdateAsync(user);
        }

        return user;
    }

    public Task UpdateLanguageAsync(
        UserEntity user,
        string languageCode,
        CancellationToken cancellationToken = default)
    {
        user.PrefferedLanguage = languageCode;
        return UpdateAsync(user, cancellationToken);
    }

    private async Task UpdateAsync(
        UserEntity user,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!await Collection.UpdateAsync(user))
        {
            throw new InvalidOperationException("The user record could not be updated.");
        }
    }

    private bool HasUsernameChanged(UserEntity user, string? username)
    {
        if (username is null || user.Username == username)
            return false;

        user.Username = username;
        return true;
    }

    private bool HasLanguageAppear(UserEntity user, string? languageCode)
    {
        if (user.PrefferedLanguage is not null || languageCode is null)
            return false;

        user.PrefferedLanguage = languageCode;
        return true;
    }
}
