using Kanban.Application.Tasks.Commands.RenameTaskCommand;

namespace Kanban.Web.Endpoints.Tasks;

public sealed class RenameTask : EndpointGroupBase
{
    public override void Map(WebApplication app) =>
        app.MapPatch("/api/tasks/{id:guid}/title", HandleAsync).WithTags("Tasks");

    private static async Task<IResult> HandleAsync(
        Guid id,
        RenameTaskRequest request,
        ISender sender,
        CancellationToken ct)
    {
        return await sender.Send(new RenameTaskCommand(id, request.Title), ct) ? Results.NoContent() : Results.NotFound();
    }
}
