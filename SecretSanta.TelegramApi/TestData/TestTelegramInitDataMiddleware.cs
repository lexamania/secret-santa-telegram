using SecretSanta.TelegramApi.Models;
using SecretSanta.TelegramApi.Services;

namespace SecretSanta.TelegramApi.TestData;

public sealed class TestTelegramInitDataMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context,
        TelegramInitDataValidator validator)
    {
        context.Items[typeof(TelegramInitData)] = new TelegramInitData(
            ApiTestData.TelegramUser,
            DateTimeOffset.Now,
            null,
            null,
            null,
            null
        );
        await next(context);
    }
}
