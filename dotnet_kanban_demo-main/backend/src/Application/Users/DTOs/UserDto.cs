using Kanban.Domain.Kanban.Enums;
using Kanban.Domain.Kanban.Entities;
using Mapster;

namespace Kanban.Application.Users.DTOs;

public sealed record UserResponseDto 
{
    public Guid Id { get; init; }
    public UserRoles Role { get; init; }
    public string UserInfo { get; init; } = "";
    public string Name { get; init;  } = "";
};

public sealed class UserMapping: IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<User, UserResponseDto>()
            .Map(dest => dest.UserInfo, src => $"{src.Name} - {src.Role}");
            // .Ignore(dest => dest.Id);
    }
}
