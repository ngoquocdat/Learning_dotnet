using Kanban.Application.Users.DTOs;
using Kanban.Domain.Users.Interfaces;
using MapsterMapper;

namespace Kanban.Application.Users.Quesries.GetUserByIdQuery;

public sealed record GetUserById(Guid Id) : IRequest<UserResponseDto?>;

public sealed class GetUserByIdQueryHandler(IUserRepository repository, IMapper mapper)
    : IRequestHandler<GetUserById, UserResponseDto?>
{
    public async Task<UserResponseDto?> Handle(GetUserById request, CancellationToken cancelToken)
    {
        var user = await repository.GetUserAsync(request.Id, cancelToken);

        return user is null
            ? null
            : mapper.Map<UserResponseDto>(user);
    }
}
