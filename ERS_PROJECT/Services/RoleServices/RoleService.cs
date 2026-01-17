using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.RoleServices;

public class RoleService : IRoleService
{
    private readonly IUserRepository repo;
    private readonly ILoggerService logger;

    public RoleService(IUserRepository repo, ILoggerService log)
    {
        this.repo = repo;
        logger = log;
    }

    public bool AssignRole(User admin, Guid userId, UsersRole newRole)
    {
        if (admin.Role != UsersRole.Administrator)
        {
            logger.Log(LogType.ERROR, "[RoleService] Only administrators can assign roles");
            return false;
        }
        if (newRole == UsersRole.Unknown)
        {
            logger.Log(LogType.WARNING, "[RoleService] Selected user role not defined");
            return false;
        }

        User user = repo.GetUserById(userId);
        if (user == null || user.Id == Guid.Empty)
        {
            logger.Log(LogType.ERROR, "[RoleService] User with selected ID doesn't exist");
            return false;
        }
        user.Role = newRole;

        logger.Log(LogType.INFO, "[RoleService] New role assigned successfully");
        return true;
    }
}
