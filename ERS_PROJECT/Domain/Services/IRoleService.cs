using Domain.Enumerations;
using Domain.Models;

namespace Domain.Services;

public interface IRoleService
{
    public bool AssignRole(User admin, Guid userId, UsersRole newRole);
}
