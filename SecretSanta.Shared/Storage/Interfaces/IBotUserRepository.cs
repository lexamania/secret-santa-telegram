using SecretSanta.Shared.Models;
using SecretSanta.Shared.Storage.Entities;

namespace SecretSanta.Shared.Storage.Interfaces;

public interface IBotUserRepository
{
    /// <summary>
    /// Finds a bot user by Telegram user ID or creates a new bot user.
    /// </summary>
    /// <param name="telegramUserId">The Telegram user ID.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The existing or newly created bot user.</returns>
    /// <exception cref="InvalidOperationException">
    /// The bot user could not be created or the transaction could not be committed.
    /// </exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    /// <exception cref="AggregateException">
    /// The operation failed and the transaction could not be rolled back.
    /// </exception>
    Task<BotUserEntity> GetOrCreateAsync(
        long telegramUserId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a bot user by Telegram user ID.
    /// </summary>
    /// <param name="telegramUserIds">The Telegram user ID.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The existing or newly created bot user.</returns>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task<BotUserEntity> GetByIdAsync(
        long telegramUserIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the bot user's current conversation state and persists the change.
    /// </summary>
    /// <param name="user">The bot user whose state will be set.</param>
    /// <param name="state">The state to persist.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>A task that completes when the state has been saved.</returns>
    /// <exception cref="InvalidOperationException">The bot user could not be updated.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task SetStateAsync(
        BotUserEntity user,
        StateModel state,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears the bot user's current conversation state and persists the change.
    /// </summary>
    /// <param name="user">The bot user whose state will be cleared.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>A task that completes when the state has been cleared.</returns>
    /// <exception cref="InvalidOperationException">The bot user could not be updated.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task ClearStateAsync(
        BotUserEntity user,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the bot user's selected room and clears the current conversation state.
    /// </summary>
    /// <param name="user">The bot user entering the room.</param>
    /// <param name="room">The room to select.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>A task that completes when the room has been selected.</returns>
    /// <exception cref="InvalidOperationException">The bot user could not be updated.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task EnterRoomAsync(
        BotUserEntity user,
        PartyRoomEntity room,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears the bot user's selected room and current conversation state.
    /// </summary>
    /// <param name="user">The bot user leaving the room.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>A task that completes when the room selection has been cleared.</returns>
    /// <exception cref="InvalidOperationException">The bot user could not be updated.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task ExitRoomAsync(
        BotUserEntity user,
        CancellationToken cancellationToken = default);
}
