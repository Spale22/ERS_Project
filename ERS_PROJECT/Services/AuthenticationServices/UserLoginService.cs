using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.AuthenticationServices;

public class UserLoginService : IUserLoginService
{
    IUserRepository userRepository;
    ILoggerService logger;

    public UserLoginService(IUserRepository repository, ILoggerService log)
    {
        userRepository = repository;
        logger = log;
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
