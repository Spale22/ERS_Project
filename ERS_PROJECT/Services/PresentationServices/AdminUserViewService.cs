using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PresentationServices;

public class AdminUserViewService : IAdminUserViewService
{
    private readonly IUserRepository userRepository;
    private readonly ILoggerService logger;

    public AdminUserViewService(IUserRepository _userRepository, ILoggerService _logger)
    {
        userRepository = _userRepository;
        logger = _logger;
    }
    public IEnumerable<User> GetAllActiveUsers()
    {
        try
        {
            IEnumerable<User> users = userRepository.GetAllUsers();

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
