namespace Kanban.Domain.Kanban.Exceptions;

public sealed class DomainValidationException(string message) : ArgumentException(message);
