using System.Reflection;

using Microsoft.Extensions.Options;

using SecretSanta.Localization.Localizers;
using SecretSanta.Shared.Configurations;
using SecretSanta.TelegramApi.Attributes;
using Telegram.Bot;

namespace SecretSanta.TelegramApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTelegramApiServices(this IServiceCollection services)
    {
        services.AddSingleton<WebAppLocalizer>();
        services.AddSingleton<ITelegramBotClient>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<TelegramBotOptions>>();
            return new TelegramBotClient(options.Value.Token);
        });

        return services.AddRequiredServices();
    }

    public static IServiceCollection AddRequiredServices(this IServiceCollection services)
    {
        var types = typeof(Program).Assembly.GetTypes();

        foreach (var type in types)
        {
            var attribute = type.GetCustomAttribute<RequiredServiceAttribute>();
            if (attribute is null)
            {
                continue;
            }

            _ = attribute.InjectionType switch
            {
                InjectionType.Transient => services.AddTransient(type),
                InjectionType.Scoped => services.AddScoped(type),
                InjectionType.Singleton => services.AddSingleton(type),
                _ => throw new ArgumentOutOfRangeException(nameof(attribute.InjectionType))
            };
        }

        return services;
    }
}
