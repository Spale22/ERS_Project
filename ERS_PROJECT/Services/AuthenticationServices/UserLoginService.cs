using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.AuthenticationServices;

public class UserLoginService : IUserLoginService
{
    IUserRepository userRepository;

    public UserLoginService(IUserRepository repository)
    {
        userRepository = repository; 
    }
    public (bool, User) Login(string username, string password)
    {
        User foundUser = userRepository.GetUserByUserName(username);
        if (foundUser.UserName != string.Empty && foundUser.Password == password)
            return (true, foundUser);
        else
            return (false, new User());
    }
}
