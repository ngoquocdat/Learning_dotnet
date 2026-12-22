namespace Kanban.Application.Boards.DTOs;

public sealed record PageOfBoards(IReadOnlyList<BoardDto> Items, int Page, int PageSize, bool HasMore);
