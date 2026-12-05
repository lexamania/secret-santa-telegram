namespace SecretSanta.TelegramApi.Attributes;

public enum InjectionType
{
    Singleton,
    Scoped,
    Transient
}

public enum ServiceEnvironment
{
    Any,
    Development,
    Production
}

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public sealed class RequiredServiceAttribute(
    InjectionType injectionType,
    Type? serviceType = default,
    ServiceEnvironment mode = ServiceEnvironment.Any) : Attribute
{
    public InjectionType InjectionType { get; } = injectionType;
    public ServiceEnvironment Mode { get; } = mode;
    public Type? ServiceType { get; } = serviceType;
}
