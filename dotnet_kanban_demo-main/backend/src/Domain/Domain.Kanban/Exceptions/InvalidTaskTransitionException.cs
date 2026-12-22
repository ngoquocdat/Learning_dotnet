namespace Kanban.Domain.Kanban.Exceptions;

public sealed class InvalidTaskTransitionException(string message) : InvalidOperationException(message);
