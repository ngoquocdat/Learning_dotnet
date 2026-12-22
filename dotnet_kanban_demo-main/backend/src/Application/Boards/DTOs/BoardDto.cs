using Kanban.Application.Tasks.DTOs;
using Kanban.Domain.Kanban.Entities;
using Mapster;

namespace Kanban.Application.Boards.DTOs;

public sealed record BoardDto(Guid Id, string Name, IReadOnlyList<TaskDto> Tasks);

public sealed class BoardMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Board, BoardDto>()
            .MapToConstructor(true)
            .Map(dest => dest.Tasks, src => src.Tasks
                .OrderBy(task => task.CreatedAt).ThenBy(task => task.Id).Take(100));
    }
}
