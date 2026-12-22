using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kanban.Infrastructure.Data;

public static class KanbanDbContextInitialiser
{
    public static async Task InitialiseDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KanbanDbContext>();
        await db.Database.EnsureCreatedAsync();
        var boardId = Guid.Parse("7b9e13dd-8bfb-48c5-9a40-ac9feb954a8e");
        var todoId = Guid.Parse("2c4a1131-697c-4e3b-bcf7-f678e8e90630");
        var progressId = Guid.Parse("9a68ea97-1540-437e-b6fa-e764579902bd");
        var now = DateTime.UtcNow;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT OR IGNORE INTO "Boards" ("Id","Name")
            VALUES ({boardId},{"Learn .NET Foundations"});
            INSERT OR IGNORE INTO "Tasks" ("Id","BoardId","Title","Status","CreatedAt","Version")
            VALUES ({todoId},{boardId},{"Read Domain entity and business invariants"},{"Todo"},{now},{Guid.Parse("aeeec74e-32b0-42e6-b84f-14abc2ae71b0")});
            INSERT OR IGNORE INTO "Tasks" ("Id","BoardId","Title","Status","CreatedAt","Version")
            VALUES ({progressId},{boardId},{"Trace request -> Application -> EF Core"},{"InProgress"},{now},{Guid.Parse("fd764df1-a9df-4a4d-8589-5ce389373c15")});
            """);
    }
}
