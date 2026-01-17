using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.AuthenticationServices;

public class UserRegistrationService : IUserRegistrationService
{
    IUserRepository userRepository;
    ILoggerService logger;

    public UserRegistrationService(IUserRepository repository, ILoggerService log)
    {
        userRepository = repository;
        logger = log;
    }

    public (bool, User) Registration(User newUser)
    {
        User existing = userRepository.GetUserByUserName(newUser.UserName);
        if (existing.UserName != string.Empty)
        {
            logger.Log(LogType.WARNING, "[UserRegistrationService] User with selected username already exists");
            return (false, new User());
        }

        bool added = userRepository.AddUser(newUser);

        if (!added)
        {
            logger.Log(LogType.ERROR, "[UserRegistrationService] User registration unsuccessful");
            return (false, new User());
        }

        logger.Log(LogType.INFO, "[UserRegistrationService] User registered successfully");
        return (true, newUser);
    }
}
