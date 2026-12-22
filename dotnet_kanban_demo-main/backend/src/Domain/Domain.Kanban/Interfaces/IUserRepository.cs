using Kanban.Domain.Kanban.Entities;

namespace Kanban.Domain.Users.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserAsync(Guid id, CancellationToken ct);
    Task AddUserAsync(User user, CancellationToken ct);
}
