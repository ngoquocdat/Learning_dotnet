using Kanban.Application.Boards.Queries.GetBoardByIdQuery;

namespace Kanban.Web.Endpoints.Boards;

public sealed class GetBoardById : EndpointGroupBase
{
    public override void Map(WebApplication app) =>
        app.MapGet("/api/boards/{id:guid}", HandleAsync).WithTags("Boards");

    private static async Task<IResult> HandleAsync(
        Guid id,
        ISender sender,
        CancellationToken ct)
    {
        var board = await sender.Send(new GetBoardByIdQuery(id), ct);
        return board is null ? Results.NotFound() : Results.Ok(board);
    }
}
