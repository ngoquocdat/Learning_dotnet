using Kanban.Domain.Kanban.Entities;
using Kanban.Domain.Kanban.Enums;
using Kanban.Domain.Boards.Interfaces;
using Kanban.Domain.Tasks.Interfaces;
using Kanban.Domain.Users.Interfaces;
using Kanban.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Kanban.Infrastructure.IntegrationTests;

public sealed class RepositoryFlowTests
{
    [Fact]
    public async Task Board_reads_are_untracked_bounded_previews_while_writes_load_all_tasks()
    {
        var services = new ServiceCollection();
        services.AddInfrastructureServices("Data Source=:memory:");
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KanbanDbContext>();
        await db.Database.OpenConnectionAsync();
        await db.Database.EnsureCreatedAsync();
        var board = new Board("A board");
        for (var i = 0; i < 105; i++)
            board.AddTask($"Task {i}");
        db.Boards.AddRange(new Board("C board"), board, new Board("B board"));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var repository = scope.ServiceProvider.GetRequiredService<IBoardRepository>();
        var ct = CancellationToken.None;

        var preview = await repository.GetBoardAsync(board.Id, ct);
        Assert.NotNull(preview);
        Assert.Equal(100, preview.Tasks.Count);
        var page = await repository.GetBoardsAsync(1, 1, ct);
        Assert.Equal("B board", Assert.Single(page).Name);
        Assert.Empty(await repository.GetBoardsAsync(3, 1, ct));
        var first = Assert.Single(await repository.GetBoardsAsync(0, 1, ct));
        Assert.Equal(board.Id, first.Id);
        Assert.Equal(100, first.Tasks.Count);
        Assert.Empty(db.ChangeTracker.Entries());

        var tracked = await repository.LoadTrackedAsync(board.Id, ct);
        Assert.NotNull(tracked);
        Assert.Equal(105, tracked.Tasks.Count);
    }

    [Fact]
    public async Task Registered_repositories_return_persisted_user_board_and_task_entities()
    {
        var services = new ServiceCollection();
        services.AddInfrastructureServices("Data Source=:memory:");
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KanbanDbContext>();
        await db.Database.OpenConnectionAsync();
        await db.Database.EnsureCreatedAsync();
        var ct = CancellationToken.None;

        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var user = new User("Repository user", UserRoles.Developer);
        await users.AddUserAsync(user, ct);

        var boards = scope.ServiceProvider.GetRequiredService<IBoardRepository>();
        var board = new Board("Repository board");
        boards.Add(board);
        await boards.SaveAsync(ct);
        db.ChangeTracker.Clear();

        var loadedBoard = await boards.LoadTrackedAsync(board.Id, ct);
        Assert.NotNull(loadedBoard);
        var task = loadedBoard.AddTask("Repository task");
        await boards.SaveAsync(ct);
        db.ChangeTracker.Clear();

        var tasks = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
        var loadedTask = await tasks.LoadTrackedAsync(task.Id, ct);
        Assert.NotNull(loadedTask);
        loadedTask.Rename("Renamed task");
        await tasks.SaveAsync(ct);
        db.ChangeTracker.Clear();

        var savedUser = await users.GetUserAsync(user.Id, ct);
        Assert.NotNull(savedUser);
        Assert.Equal(user.Name, savedUser.Name);
        var savedBoard = await boards.GetBoardAsync(board.Id, ct);
        Assert.NotNull(savedBoard);
        Assert.Equal("Renamed task", Assert.Single(savedBoard.Tasks).Title);
        Assert.Single(await boards.GetBoardsAsync(0, 10, ct));
        var savedTask = await tasks.GetTaskAsync(task.Id, ct);
        Assert.NotNull(savedTask);
        Assert.Equal("Renamed task", savedTask.Title);
        Assert.Null(await tasks.LoadTrackedAsync(Guid.NewGuid(), ct));
        Assert.Null(await tasks.GetTaskAsync(Guid.NewGuid(), ct));
        Assert.Null(await boards.GetBoardAsync(Guid.NewGuid(), ct));
    }
}
