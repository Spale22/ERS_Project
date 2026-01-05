using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.AuthenticationServices;

public class UserRegistrationService : IUserRegistrationService
{
    IUserRepository userRepository;

    public UserRegistrationService(IUserRepository repository)
    {
        userRepository = repository;
    }

    public (bool, User) Registration(User newUser)
    {
        User existing = userRepository.GetUserByUserName(newUser.UserName);
        if (existing.UserName == string.Empty)
            return (false, new User());

        bool added = userRepository.AddUser(newUser);

        if (!added)
            return (false, new User());

        return (true, newUser);
    }
}
