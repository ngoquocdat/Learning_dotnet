using Kanban.Domain.Kanban.Entities;

namespace Kanban.Domain.Tasks.Interfaces;

public interface ITaskRepository
{
    Task<KanbanTask?> GetTaskAsync(Guid id, CancellationToken ct);
    Task<KanbanTask?> LoadTrackedAsync(Guid id, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
