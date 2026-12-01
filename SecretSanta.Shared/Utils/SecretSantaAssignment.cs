using SecretSanta.Shared.Storage.Entities;

namespace SecretSanta.Shared.Utils;

public static class SecretSantaAssignment
{
    public static long[]? TryCreate(
        IReadOnlyList<ParticipantEntity> participants,
        IReadOnlyList<ExcludedPairEntity> excludedPairs)
    {
        var random = Random.Shared;
        var excludedPairsSet = excludedPairs
            .Select(pair => (
                First: Math.Min(
                    pair.FirstParticipantTelegramUserId,
                    pair.SecondParticipantTelegramUserId),
                Second: Math.Max(
                    pair.FirstParticipantTelegramUserId,
                    pair.SecondParticipantTelegramUserId)))
            .ToHashSet();
        var possibleTargets = Enumerable.Range(0, participants.Count)
            .Select(giverIndex => Enumerable.Range(0, participants.Count)
                .Where(targetIndex =>
                    targetIndex != giverIndex
                    && !excludedPairsSet.Contains((
                        First: Math.Min(
                            participants[giverIndex].TelegramUserId,
                            participants[targetIndex].TelegramUserId),
                        Second: Math.Max(
                            participants[giverIndex].TelegramUserId,
                            participants[targetIndex].TelegramUserId))))
                .ToList())
            .ToArray();

        foreach (var targets in possibleTargets)
            Shuffle(targets, random);

        var giverOrder = Enumerable.Range(0, participants.Count).ToList();
        Shuffle(giverOrder, random);
        var giverForTarget = Enumerable.Repeat(-1, participants.Count).ToArray();
        var targetForGiver = Enumerable.Repeat(-1, participants.Count).ToArray();

        foreach (var giverIndex in giverOrder)
        {
            if (!TryAssignTarget(giverIndex, new bool[participants.Count]))
                return null;
        }

        return targetForGiver
            .Select(index => participants[index].TelegramUserId)
            .ToArray();

        bool TryAssignTarget(int giverIndex, bool[] visitedTargets)
        {
            foreach (var targetIndex in possibleTargets[giverIndex])
            {
                if (visitedTargets[targetIndex])
                    continue;

                visitedTargets[targetIndex] = true;
                var previousGiver = giverForTarget[targetIndex];
                if (previousGiver < 0 || TryAssignTarget(previousGiver, visitedTargets))
                {
                    giverForTarget[targetIndex] = giverIndex;
                    targetForGiver[giverIndex] = targetIndex;
                    return true;
                }
            }

            return false;
        }
    }

    private static void Shuffle<T>(IList<T> items, Random random)
    {
        for (var index = items.Count - 1; index > 0; index--)
        {
            var swapIndex = random.Next(index + 1);
            (items[index], items[swapIndex]) = (items[swapIndex], items[index]);
        }
    }
}
