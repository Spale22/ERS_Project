using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PresentationServices;

public class RoleService : IRoleService
{
    IUserRepository repo;
    ILoggerService logger;

    public RoleService(IUserRepository repo, ILoggerService log)
    {
        this.repo = repo;
        logger = log;
    }

    public bool AssignRole(User admin, Guid userId, UsersRole newRole)
    {
        if (admin.Role != UsersRole.Administrator && newRole == UsersRole.Unknown)
        {
            logger.Log(LogType.WARNING, "Selected user role not defined");
            return false;
        }

        User user = repo.GetUserById(userId);
        if (user == null || user.Id == Guid.Empty)
        {
            logger.Log(LogType.ERROR, "User with selected ID doesn't exist");
            return false;
        }
        user.Role = newRole;

        logger.Log(LogType.INFO, "New role assigned successfully");
        return true;
    }
}
