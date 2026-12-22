using Kanban.Domain.Kanban.Enums;
using Kanban.Domain.Kanban.Entities;
using Kanban.Domain.Users.Interfaces;
using MediatR;

public sealed record AddUserCommand(string Name, UserRoles Role): IRequest<Guid>;

public sealed record AddUserCommandHandler(IUserRepository repository)
    :IRequestHandler<AddUserCommand, Guid>
{
    public async Task<Guid> Handle(
        AddUserCommand request, 
        CancellationToken cancelationToken)
    {
        var user = new User(request.Name, request.Role);
        await repository.AddUserAsync(user, cancelationToken);

        return user.Id;
    }
}
