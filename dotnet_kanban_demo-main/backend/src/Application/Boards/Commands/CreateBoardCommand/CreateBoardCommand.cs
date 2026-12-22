using Kanban.Domain.Kanban.Entities;

namespace Kanban.Application.Boards.Commands.CreateBoardCommand;

public sealed record CreateBoardCommand(string Name) : IRequest<Guid>;

public sealed class CreateBoardCommandHandler(IBoardRepository repository)
    : IRequestHandler<CreateBoardCommand, Guid>
{
    public async Task<Guid> Handle(CreateBoardCommand request, CancellationToken ct)
    {
        var board = new Board(request.Name);
        repository.Add(board);
        await repository.SaveAsync(ct);
        return board.Id;
    }
}
