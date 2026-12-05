using SecretSanta.TelegramApi.Models;
using SecretSanta.TelegramApi.Services;

namespace SecretSanta.TelegramApi.Middleware;

public sealed class TelegramInitDataMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context,
        TelegramInitDataValidator validator,
        ILogger<TelegramInitDataMiddleware> logger)
    {
        if (!context.Request.Path.StartsWithSegments("/api")
            || context.Request.Path.StartsWithSegments("/api/health")
            || context.Request.Path.StartsWithSegments("/api/localization")
            || context.Request.Path.StartsWithSegments("/api/languages"))
        {
            await next(context);
            return;
        }

        var initData = context.Request.Headers["X-Telegram-Init-Data"].ToString();
        if (!validator.TryValidate(initData, out var telegramInitData, out var failureReason))
        {
            logger.LogWarning(
                "Rejected Telegram initData for {Method} {Path}: {FailureReason}. HeaderPresent={HeaderPresent}, HeaderLength={HeaderLength}",
                context.Request.Method,
                context.Request.Path,
                failureReason,
                initData.Length > 0,
                initData.Length);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        logger.LogDebug(
            "Validated Telegram initData for {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        context.Items[typeof(TelegramInitData)] = telegramInitData;
        await next(context);
    }
}
