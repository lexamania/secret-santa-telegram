using SecretSanta.Shared.Storage.Repositories;

namespace SecretSanta.Shared.Storage.Interfaces;

public interface ISantaDatabase : IDisposable
{
    IUserRepository Users { get; }
    IBotUserRepository BotUsers { get; }
    IRoomRepository Rooms { get; }
}
