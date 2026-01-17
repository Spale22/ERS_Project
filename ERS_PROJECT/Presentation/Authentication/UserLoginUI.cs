using Domain.Models;
using Domain.Services;

namespace Presentation.Authentication;

public class UserLoginUI
{
    private readonly IUserLoginService userLoginService;

    public UserLoginUI(IUserLoginService _userLoginService)
    {
        userLoginService = _userLoginService;
    }

    public bool TryLogin(out User user)
    {
        user = new User();
        bool successedLogin = false;
        string username;
        string password;

        while (!successedLogin)
        {
            Console.Write("Username: ");
            username = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Password: ");
            password = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine("----------------------------------------------");


            (successedLogin, user) = userLoginService.Login(username, password);
        }

        return successedLogin;
    }
}
