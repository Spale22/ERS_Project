using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.AuthenticationServices;

public class UserLoginService : IUserLoginService
{
    private readonly IUserRepository userRepository;
    private readonly ILoggerService logger;

    public UserLoginService(IUserRepository _userRepository, ILoggerService _logger)
    {
        userRepository = _userRepository;
        logger = _logger;
    }
    public (bool, User) Login(string username, string password)
    {
        User foundUser = userRepository.GetUserByUserName(username);
        if (foundUser.UserName != string.Empty && foundUser.Password == password)
        {
            logger.Log(LogType.INFO, "[UserLoginService] User logged in successfully");
            return (true, foundUser);
        }
        else
        {
            logger.Log(LogType.ERROR, "[UserLoginService] User login unsuccessful");
            return (false, new User());
        }
    }
}
