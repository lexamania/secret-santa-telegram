using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SecretSanta.TelegramBot.Services;

public sealed class TelegramBotHostedService(
    TelegramBotService telegramBot,
    ILogger<TelegramBotService> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Telegram bot starting at {UtcNow}", DateTime.UtcNow);

        await telegramBot.Initialize();
        await telegramBot.VerifyBotInfo();
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Telegram bot stopping at {UtcNow}", DateTime.UtcNow);
        return Task.CompletedTask;
    }
}
