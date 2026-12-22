namespace Kanban.Application.Tasks.Commands.CreateTaskCommand;

public sealed record CreateTaskCommand(Guid BoardId, string Title) : IRequest<Guid?>;

public sealed class CreateTaskCommandHandler(IBoardRepository repository)
    : IRequestHandler<CreateTaskCommand, Guid?>
{
    public async Task<Guid?> Handle(CreateTaskCommand request, CancellationToken ct)
    {
        var board = await repository.LoadTrackedAsync(request.BoardId, ct);
        if (board is null)
        {
            return null;
        }

        var task = board.AddTask(request.Title); // Domain owns validation, not the endpoint.
        await repository.SaveAsync(ct); // DbContext's SaveChanges = one Unit of Work.
        return task.Id;
    }
}
