using Kanban.Application.Boards.Commands.CreateBoardCommand;
using Kanban.Infrastructure.Services;
using Kanban.Web.Idempotency;

namespace Kanban.Web.Endpoints.Boards;

public sealed class CreateBoard : EndpointGroupBase
{
    public override void Map(WebApplication app) =>
        app.MapPost("/api/boards", HandleAsync).WithTags("Boards");

    private static async Task<IResult> HandleAsync(
        HttpContext http,
        CreateBoardRequest request,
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

        var id = await idempotency.ExecuteAsync(key, "board:create", request.Name ?? "",
            async () => await sender.Send(new CreateBoardCommand(request.Name!), ct), ct);
        return Results.Created($"/api/boards/{id}", new
        {
            id
        });
    }
}
