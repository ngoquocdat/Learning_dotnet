using Kanban.Domain.Kanban.Enums;

namespace Kanban.Application.Tasks.Commands.ChangeTaskStatusCommand;

public sealed record ChangeTaskStatusCommand(Guid TaskId, KanbanTaskStatus Status) : IRequest<bool>;

public sealed class ChangeTaskStatusCommandHandler(ITaskRepository repository)
    : IRequestHandler<ChangeTaskStatusCommand, bool>
{
    public async Task<bool> Handle(ChangeTaskStatusCommand request, CancellationToken ct)
    {
        var task = await repository.LoadTrackedAsync(request.TaskId, ct);
        if (task is null)
        {
            return false;
        }

        task.MoveTo(request.Status);
        await repository.SaveAsync(ct);
        return true;
    }
}
