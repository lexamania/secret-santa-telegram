using SecretSanta.TelegramApi.Attributes;

namespace SecretSanta.TelegramApi.Extensions;

public static class ServiceEnvironmentExtensions
{
    extension (ServiceEnvironment environment)
    {
        public bool ShouldBeAdded(ServiceEnvironment currentEnvironment)
            => environment == ServiceEnvironment.Any || environment == currentEnvironment;
    }
}
