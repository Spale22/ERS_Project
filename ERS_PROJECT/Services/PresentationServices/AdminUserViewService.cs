using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PresentationServices;

public class AdminUserViewService : IAdminUserViewService
{
    IUserRepository repo;
    ILoggerService logger;

    public AdminUserViewService(IUserRepository userRepository, ILoggerService log)
    {
        repo = userRepository;
        logger = log;
    }
    public IEnumerable<User> GetAllActiveUsers()
    {
        try
        {
            IEnumerable<User> users = repo.GetAllUsers();

            logger.Log(LogType.INFO, "[AdminUserViewService] Users retrieved successfully");
            return users;
        }
        catch
        {
            logger.Log(LogType.ERROR, "[AdminUserViewService] No active users");
            return new List<User>();
        }
    }
}
