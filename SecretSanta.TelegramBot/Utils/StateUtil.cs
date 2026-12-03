using SecretSanta.TelegramBot.Models.States.Base;

namespace SecretSanta.TelegramBot.Utils;

public static class StateUtil
{
    public static string[] CalculateStates(IState state)
        => state.Parrent is null
            ? [state.Title]
            : [..CalculateStates(state.Parrent), state.Title];
}
