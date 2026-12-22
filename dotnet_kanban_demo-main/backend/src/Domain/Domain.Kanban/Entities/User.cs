using Kanban.Domain.Kanban.Enums;
using Kanban.Domain.Kanban.Exceptions;

namespace Kanban.Domain.Kanban.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = "";
    public UserRoles Role { get; private set; }

    private User() {} // Dùng cho EF Core.

    // public void ChangeUserRole (UserRoles role, Guid id)
    // {
    //     // User identity and get async user.
    // }

    // Constructor
    public User(string name, UserRoles role)
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new DomainValidationException("Name is required");
        }

        if(name.Trim().Length > 100)
        {
            throw new DomainValidationException("Name must not exceed 100 characters");
        }

        // Validate if role not exceed inside definition UserRoles.
        if(!Enum.IsDefined(typeof(UserRoles), role))
        {
            throw new DomainValidationException("Invalid user role");
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Role = role;
    }

}  
