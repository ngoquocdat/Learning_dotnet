using Kanban.Infrastructure.Data;
using Kanban.Infrastructure.Persistence;
using Kanban.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Kanban.Domain.Users.Interfaces;
using Kanban.Domain.Boards.Interfaces;
using Kanban.Domain.Tasks.Interfaces;

namespace Kanban.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this IServiceCollection services, string connectionString)
    {
        // Khai báo Dependency Injections
        services.AddDbContext<KanbanDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IBoardRepository, EfBoardRepository>();
        services.AddScoped<ITaskRepository, EfTaskRepository>();
        services.AddScoped<IdempotencyService>();
        services.AddScoped<IUserRepository, EfUserRepository>();
    }
}
