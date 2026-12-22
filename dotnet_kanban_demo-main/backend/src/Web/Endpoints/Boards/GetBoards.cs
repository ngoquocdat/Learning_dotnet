using Kanban.Application.Boards.Queries.GetBoardsQuery;

namespace Kanban.Web.Endpoints.Boards;

public sealed class GetBoards : EndpointGroupBase
{
    public override void Map(WebApplication app) =>
        app.MapGet("/api/boards", HandleAsync).WithTags("Boards");

    private static async Task<IResult> HandleAsync(
        int? page,
        int? pageSize,
        ISender sender,
        CancellationToken ct)
    {
        // Defensive bounds prevent unbounded DB materialization and invalid Skip() arithmetic.
        if (page is < 1 or > 100000 || pageSize is < 1 or > 50)
        {
            return Results.BadRequest(new
            {
                error = "page must be 1..100000 and pageSize must be 1..50"
            });
        }

        return Results.Ok(await sender.Send(new GetBoardsQuery(page ?? 1, pageSize ?? 20), ct));
    }
}
