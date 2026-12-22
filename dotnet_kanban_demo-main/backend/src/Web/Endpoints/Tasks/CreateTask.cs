using Kanban.Application.Tasks.Commands.CreateTaskCommand;
using Kanban.Infrastructure.Services;
using Kanban.Web.Idempotency;

namespace Kanban.Web.Endpoints.Tasks;

public sealed class CreateTask : EndpointGroupBase
{
    public override void Map(WebApplication app) =>
        app.MapPost("/api/boards/{id:guid}/tasks", HandleAsync).WithTags("Tasks");

    private static async Task<IResult> HandleAsync(
        Guid id,
        HttpContext http,
        CreateTaskRequest request,
        ISender sender,
        IdempotencyService idempotency,
        CancellationToken ct)
    {
        if (!IdempotencyKey.TryRead(http, out var key))
        {
            return Results.BadRequest(new
            {
                error = "Idempotency-Key header (1..128 chars) is required"
            });
        }

        var taskId = await idempotency.ExecuteAsync(key, $"task:create:{id}", request.Title ?? "",
            () => sender.Send(new CreateTaskCommand(id, request.Title!), ct), ct);
        return taskId is null ? Results.NotFound() : Results.Created($"/api/tasks/{taskId}", new
        {
            id = taskId
        });
    }
}
