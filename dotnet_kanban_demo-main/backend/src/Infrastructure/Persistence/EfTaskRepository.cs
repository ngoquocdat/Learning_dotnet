using Kanban.Domain.Kanban.Entities;
using Kanban.Domain.Tasks.Interfaces;
using Kanban.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence;

public sealed class EfTaskRepository(KanbanDbContext db) : ITaskRepository
{
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    public Task<KanbanTask?> LoadTrackedAsync(Guid id, CancellationToken ct) =>
        db.Tasks.FirstOrDefaultAsync(task => task.Id == id, ct);

    public Task<KanbanTask?> GetTaskAsync(Guid id, CancellationToken ct) =>
        db.Tasks.AsNoTracking().FirstOrDefaultAsync(task => task.Id == id, ct);
}
