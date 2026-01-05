using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PresentationServices;

public class RoleService : IRoleService
{
    private readonly IUserRepository repo;

    public RoleService(IUserRepository repo)
    {
        this.repo = repo;
    }

    public bool AssignRole(User admin, Guid userId, UsersRole newRole)
    {
        if (admin.Role != UsersRole.Administrator && newRole == UsersRole.Unknown)
        {
            return false;
        }

        User user = repo.GetUserById(userId);
        if (user == null || user.Id == Guid.Empty)
        {
            return false;
        }
        user.Role = newRole;
        return true;
    }
}
