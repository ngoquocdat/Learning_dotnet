using Kanban.Domain.Kanban.Entities;
using Kanban.Domain.Users.Interfaces;
using Kanban.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence;

public sealed class EfUserRepository(KanbanDbContext db) : IUserRepository
{
    public async Task AddUserAsync(User user, CancellationToken ct)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
    }

    public async Task<User?> GetUserAsync(Guid id, CancellationToken ct)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == id, ct);

        return user;
    } 
}
