using Kanban.Application;
using Kanban.Application.Boards.Commands.CreateBoardCommand;
using Kanban.Application.Boards.Queries.GetBoardByIdQuery;
using Kanban.Application.Boards.Queries.GetBoardsQuery;
using Kanban.Application.Tasks.Commands.ChangeTaskStatusCommand;
using Kanban.Application.Tasks.Commands.CreateTaskCommand;
using Kanban.Application.Tasks.Commands.RenameTaskCommand;
using Kanban.Application.Tasks.Queries.GetTaskByIdQuery;
using Kanban.Application.Users.DTOs;
using Kanban.Application.Users.Quesries.GetUserByIdQuery;
using Kanban.Domain.Kanban.Enums;
using Kanban.Infrastructure.Data;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Kanban.Infrastructure.IntegrationTests;

public sealed class ApplicationFlowTests
{
    [Theory]
    [InlineData(1, 2, true, "A board")]
    [InlineData(2, 1, false, "C board")]
    [InlineData(3, 0, false, null)]
    public async Task Board_list_mapping_preserves_pagination(
        int page, int count, bool hasMore, string? firstName)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplicationServices();
        services.AddInfrastructureServices("Data Source=:memory:");
        services.AddMapster();
        TypeAdapterConfig.GlobalSettings.Scan(typeof(UserMapping).Assembly);
        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KanbanDbContext>();
        await db.Database.OpenConnectionAsync();
        await db.Database.EnsureCreatedAsync();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        foreach (var name in new[] { "C board", "A board", "B board" })
            await sender.Send(new CreateBoardCommand(name));
        db.ChangeTracker.Clear();

        var result = await sender.Send(new GetBoardsQuery(page, 2));

        Assert.Equal(page, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(count, result.Items.Count);
        Assert.Equal(hasMore, result.HasMore);
        if (firstName is not null)
            Assert.Equal(firstName, result.Items[0].Name);
        Assert.Empty(db.ChangeTracker.Entries());
    }

    [Fact]
    public async Task Registered_handlers_persist_and_query_users_boards_and_tasks()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplicationServices();
        services.AddInfrastructureServices("Data Source=:memory:");
        services.AddMapster();
        TypeAdapterConfig.GlobalSettings.Scan(typeof(UserMapping).Assembly);

        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<KanbanDbContext>();
        await db.Database.OpenConnectionAsync();
        await db.Database.EnsureCreatedAsync();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var userId = await sender.Send(new AddUserCommand("Flow user", UserRoles.Developer));
        db.ChangeTracker.Clear();
        var user = await sender.Send(new GetUserById(userId));
        Assert.NotNull(user);
        Assert.Equal(userId, user.Id);
        Assert.Equal("Flow user - Developer", user.UserInfo);
        Assert.Equal(UserRoles.Developer, user.Role);

        var boardId = await sender.Send(new CreateBoardCommand("Flow board"));
        db.ChangeTracker.Clear();
        var taskId = await sender.Send(new CreateTaskCommand(boardId, "Flow task"));
        Assert.NotNull(taskId);
        db.ChangeTracker.Clear();
        Assert.True(await sender.Send(new RenameTaskCommand(taskId.Value, "Renamed flow task")));
        db.ChangeTracker.Clear();
        Assert.True(await sender.Send(new ChangeTaskStatusCommand(
            taskId.Value, KanbanTaskStatus.InProgress)));
        db.ChangeTracker.Clear();

        var task = await sender.Send(new GetTaskByIdQuery(taskId.Value));
        Assert.NotNull(task);
        Assert.Equal("Renamed flow task", task.Title);
        Assert.Equal(KanbanTaskStatus.InProgress, task.Status);
        var board = await sender.Send(new GetBoardByIdQuery(boardId));
        Assert.NotNull(board);
        Assert.Equal("Flow board", board.Name);
        Assert.Equal(task.Id, Assert.Single(board.Tasks).Id);
        Assert.Equal("Renamed flow task", Assert.Single(board.Tasks).Title);
        Assert.Equal(KanbanTaskStatus.InProgress, Assert.Single(board.Tasks).Status);
        Assert.Equal(boardId, Assert.Single((await sender.Send(new GetBoardsQuery(1, 10))).Items).Id);

        var missingId = Guid.NewGuid();
        Assert.Null(await sender.Send(new GetUserById(missingId)));
        Assert.Null(await sender.Send(new GetBoardByIdQuery(missingId)));
        Assert.Null(await sender.Send(new GetTaskByIdQuery(missingId)));
    }
}
