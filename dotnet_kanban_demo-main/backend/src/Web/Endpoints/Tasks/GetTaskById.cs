using Kanban.Application.Tasks.Queries.GetTaskByIdQuery;

namespace Kanban.Web.Endpoints.Tasks;

public sealed class GetTaskById : EndpointGroupBase
{
    public override void Map(WebApplication app) =>
        app.MapGet("/api/tasks/{id:guid}", HandleAsync).WithTags("Tasks");

    private static async Task<IResult> HandleAsync(
        Guid id,
        ISender sender,
        CancellationToken ct)
    {
        var task = await sender.Send(new GetTaskByIdQuery(id), ct);
        return task is null ? Results.NotFound() : Results.Ok(task);
    }
}
