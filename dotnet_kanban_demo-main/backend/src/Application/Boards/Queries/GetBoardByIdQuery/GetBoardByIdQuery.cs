using MapsterMapper;

namespace Kanban.Application.Boards.Queries.GetBoardByIdQuery;

public sealed record GetBoardByIdQuery(Guid Id) : IRequest<BoardDto?>;

public sealed class GetBoardByIdQueryHandler(IBoardRepository repository, IMapper mapper)
    : IRequestHandler<GetBoardByIdQuery, BoardDto?>
{
    public async Task<BoardDto?> Handle(GetBoardByIdQuery request, CancellationToken ct)
    {
        var board = await repository.GetBoardAsync(request.Id, ct);
        return board is null ? null : mapper.Map<BoardDto>(board);
    }
}
