using MapsterMapper;

namespace Kanban.Application.Boards.Queries.GetBoardsQuery;

public sealed record GetBoardsQuery(int Page, int PageSize) : IRequest<PageOfBoards>;

public sealed class GetBoardsQueryHandler(IBoardRepository repository, IMapper mapper)
    : IRequestHandler<GetBoardsQuery, PageOfBoards>
{
    public async Task<PageOfBoards> Handle(GetBoardsQuery request, CancellationToken ct)
    {
        var boards = await repository.GetBoardsAsync(
            (request.Page - 1) * request.PageSize, request.PageSize + 1, ct);
        var items = mapper.Map<List<BoardDto>>(boards.Take(request.PageSize).ToList());
        return new PageOfBoards(items, request.Page, request.PageSize,
            boards.Count > request.PageSize);
    }
}
