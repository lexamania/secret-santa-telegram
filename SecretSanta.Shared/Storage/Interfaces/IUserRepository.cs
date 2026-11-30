using SecretSanta.Shared.Storage.Entities;

namespace SecretSanta.Shared.Storage.Interfaces;

public interface IUserRepository
{
    /// <summary>
    /// Finds a user by their Telegram user ID.
    /// </summary>
    /// <param name="telegramUserId">The Telegram user ID.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The user if found; otherwise <see langword="null"/>.</returns>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task<UserEntity?> GetByIdAsync(
        long telegramUserId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a user or creates one, updating the username and initially missing language when provided.
    /// </summary>
    /// <param name="telegramUserId">The Telegram user ID.</param>
    /// <param name="username">The current Telegram username, if available.</param>
    /// <param name="languageCode">The user's Telegram language code, if available.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The existing or newly created user.</returns>
    /// <exception cref="InvalidOperationException">An existing user could not be updated or the transaction could not be committed.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled; the transaction is rolled back.</exception>
    /// <exception cref="AggregateException">The operation failed and the transaction could not be rolled back.</exception>
    Task<UserEntity> GetOrCreateAsync(
        long telegramUserId,
        string? username,
        string? languageCode = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates user's preferred language
    /// </summary>
    /// <param name="user">The user to update.</param>
    /// <param name="languageCode">Supported language.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>A task that completes when language has been updated.</returns>
    Task UpdateLanguageAsync(
        UserEntity user,
        string languageCode,
        CancellationToken cancellationToken = default);
}
