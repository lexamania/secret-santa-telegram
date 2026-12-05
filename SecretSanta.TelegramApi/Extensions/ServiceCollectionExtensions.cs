using System.Reflection;

using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Options;

using SecretSanta.Localization.Localizers;
using SecretSanta.Shared.Configurations;
using SecretSanta.TelegramApi.Attributes;
using SecretSanta.TelegramApi.Controllers;

using Telegram.Bot;

namespace SecretSanta.TelegramApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTelegramApiServices(
        this IServiceCollection services,
        bool isDevelopment)
    {
        services.AddSingleton<WebAppLocalizer>();
        services.AddSingleton<ITelegramBotClient>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<TelegramBotOptions>>();
            return new TelegramBotClient(options.Value.Token);
        });

        services.AddControllers();

        return services.AddRequiredServices(isDevelopment
            ? ServiceEnvironment.Development
            : ServiceEnvironment.Production);
    }

    public static IServiceCollection AddRequiredServices(
        this IServiceCollection services,
        ServiceEnvironment environment)
    {
        var types = typeof(Program).Assembly.GetTypes();

        foreach (var type in types)
        {
            var attribute = type.GetCustomAttribute<RequiredServiceAttribute>();
            if (attribute is null || !attribute.Mode.ShouldBeAdded(environment))
            {
                continue;
            }

            var serviceType = attribute.ServiceType ?? type;
            _ = attribute.InjectionType switch
            {
                InjectionType.Transient => services.AddTransient(serviceType, type),
                InjectionType.Scoped => services.AddScoped(serviceType, type),
                InjectionType.Singleton => services.AddSingleton(serviceType, type),
                _ => throw new ArgumentOutOfRangeException(nameof(attribute.InjectionType))
            };
        }

        return services;
    }
}
