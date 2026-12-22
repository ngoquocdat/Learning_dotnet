using Kanban.Domain.Kanban.Enums;

namespace Kanban.Web.Endpoints.Tasks;

public sealed class ChangeStatusRequest
{
    public required KanbanTaskStatus Status
    { get; init; }
}
