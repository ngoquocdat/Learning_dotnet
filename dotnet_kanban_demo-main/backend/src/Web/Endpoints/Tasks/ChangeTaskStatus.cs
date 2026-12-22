using Kanban.Application.Tasks.Commands.ChangeTaskStatusCommand;

namespace Kanban.Web.Endpoints.Tasks;

public sealed class ChangeTaskStatus : EndpointGroupBase
{
    public override void Map(WebApplication app) =>
        app.MapPatch("/api/tasks/{id:guid}/status", HandleAsync).WithTags("Tasks");

    private static async Task<IResult> HandleAsync(
        Guid id,
        ChangeStatusRequest request,
        ISender sender,
        CancellationToken ct)
    {
        return await sender.Send(new ChangeTaskStatusCommand(id, request.Status), ct) ? Results.NoContent() : Results.NotFound();
    }
}
