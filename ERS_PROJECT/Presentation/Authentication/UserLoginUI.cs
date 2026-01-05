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
        string? username = "", password = "";

        while(!successedLogin)
        {
            Console.Write("Username: ");
            username = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            password = Console.ReadLine() ?? "";

            (successedLogin, user) = userLoginService.Login(username.Trim(), password.Trim());
        }
         
        return successedLogin;
    }
}
