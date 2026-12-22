using Kanban.Domain.Kanban.Entities;

namespace Kanban.Domain.Boards.Interfaces;

public interface IBoardRepository
{
    Task<Board?> GetBoardAsync(Guid id, CancellationToken ct);
    // Read-only board snapshots contain at most 100 tasks; use LoadTrackedAsync for writes.
    Task<IReadOnlyList<Board>> GetBoardsAsync(int skip, int take, CancellationToken ct);
    Task<Board?> LoadTrackedAsync(Guid id, CancellationToken ct);
    void Add(Board board);
    Task SaveAsync(CancellationToken ct);
}
