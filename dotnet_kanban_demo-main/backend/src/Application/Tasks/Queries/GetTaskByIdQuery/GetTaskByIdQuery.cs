using MapsterMapper;

namespace Kanban.Application.Tasks.Queries.GetTaskByIdQuery;

public sealed record GetTaskByIdQuery(Guid Id) : IRequest<TaskDto?>;

public sealed class GetTaskByIdQueryHandler(ITaskRepository repository, IMapper mapper)
    : IRequestHandler<GetTaskByIdQuery, TaskDto?>
{
    public async Task<TaskDto?> Handle(GetTaskByIdQuery request, CancellationToken ct)
    {
        var task = await repository.GetTaskAsync(request.Id, ct);
        return task is null ? null : mapper.Map<TaskDto>(task);
    }
}
