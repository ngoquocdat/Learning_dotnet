using Kanban.Infrastructure.Data;
using Kanban.Domain.Boards.Interfaces;
using Kanban.Domain.Kanban.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence;

// Scoped repository shares a Scoped DbContext per HTTP request; DbContext is NOT thread-safe.
public sealed class EfBoardRepository(KanbanDbContext db) : IBoardRepository
{
    public void Add(Board board) => db.Boards.Add(board);
    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    // Tracking is intentionally enabled for writes: EF's ChangeTracker detects mutations.
    public Task<Board?> LoadTrackedAsync(Guid id, CancellationToken ct) =>
        db.Boards.Include(b => b.Tasks).FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<IReadOnlyList<Board>> GetBoardsAsync(int skip, int take, CancellationToken ct)
    {
        return await ReadBoards()
            .OrderBy(board => board.Name).ThenBy(board => board.Id)
            .Skip(skip).Take(take)
            .ToListAsync(ct);
    }

    public Task<Board?> GetBoardAsync(Guid id, CancellationToken ct) =>
        ReadBoards().FirstOrDefaultAsync(board => board.Id == id, ct);

    // Keep reads bounded and detached; writes load the complete tracked aggregate above.
    private IQueryable<Board> ReadBoards() =>
        db.Boards.AsNoTracking()
            .Include(board => board.Tasks.OrderBy(task => task.CreatedAt)
                .ThenBy(task => task.Id).Take(100));
}
