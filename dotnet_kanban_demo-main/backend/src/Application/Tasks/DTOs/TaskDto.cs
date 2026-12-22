using Kanban.Domain.Kanban.Enums;
using Kanban.Domain.Kanban.Entities;
using Mapster;

namespace Kanban.Application.Tasks.DTOs;

public sealed record TaskDto(Guid Id, string Title, KanbanTaskStatus Status);

public sealed class TaskMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<KanbanTask, TaskDto>().MapToConstructor(true);
    }
}
