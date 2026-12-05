using SecretSanta.TelegramApi.Models;

namespace SecretSanta.TelegramApi.Extensions;

public static class ServiceResultExtensions
{
    extension<T>(ServiceResult<T> result)
    {
        public IResult ToHttpResult()
        {
            return result.Status switch
            {
                ServiceResultStatus.Success => Results.Ok(result.Value),
                ServiceResultStatus.NotFound => Results.NotFound(new { error = result.Error }),
                ServiceResultStatus.Conflict => Results.Conflict(new { error = result.Error }),
                ServiceResultStatus.Invalid => Results.BadRequest(new { error = result.Error }),
                _ => throw new InvalidOperationException($"Unexpected service result status: {result.Status}.")
            };
        }
    }
}
