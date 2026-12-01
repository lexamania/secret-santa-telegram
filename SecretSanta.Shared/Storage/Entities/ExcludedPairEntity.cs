namespace SecretSanta.Shared.Storage.Entities;

public sealed class ExcludedPairEntity
{
    public long FirstParticipantTelegramUserId { get; set; }
    public long SecondParticipantTelegramUserId { get; set; }

    public bool Matches(long firstTelegramUserId, long secondTelegramUserId)
        => (FirstParticipantTelegramUserId == firstTelegramUserId
            && SecondParticipantTelegramUserId == secondTelegramUserId)
            || (FirstParticipantTelegramUserId == secondTelegramUserId
                && SecondParticipantTelegramUserId == firstTelegramUserId);
}
