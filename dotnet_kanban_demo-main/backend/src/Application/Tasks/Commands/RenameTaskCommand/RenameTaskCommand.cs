namespace Kanban.Application.Tasks.Commands.RenameTaskCommand;

public sealed record RenameTaskCommand(Guid TaskId, string Title) : IRequest<bool>;

public sealed class RenameTaskCommandHandler(ITaskRepository repository)
    : IRequestHandler<RenameTaskCommand, bool>
{
    public async Task<bool> Handle(RenameTaskCommand request, CancellationToken ct)
    {
        var task = await repository.LoadTrackedAsync(request.TaskId, ct);
        if (task is null)
        {
            return false;
        }

        task.Rename(request.Title);
        await repository.SaveAsync(ct);
        return true;
    }
}
