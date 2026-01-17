using Domain.Models;

namespace Presentation.Authentication;

public class AuthenticationMenu
{
    private readonly UserLoginUI userLoginUI;
    private readonly UserRegistrationUI userRegistrationUI;

    public AuthenticationMenu(UserLoginUI _userLogin, UserRegistrationUI _userRegistrationUI)
    {
        userLoginUI = _userLogin;
        userRegistrationUI = _userRegistrationUI;
    }

    public User DisplayAuthentication()
    {
        Console.WriteLine("\n==============================================");
        Console.WriteLine("             AUTHENTICATION MENU              ");
        Console.WriteLine("==============================================");

        Console.WriteLine("1 - Login");
        Console.WriteLine("2 - Register");
        Console.WriteLine("----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";
        Console.WriteLine("----------------------------------------------");


        switch (choice)
        {
            case "1":
                if (userLoginUI.TryLogin(out User user))
                    return user;
                return new User();

            case "2":
                userRegistrationUI.TryRegister();
                return new User();

            default:
                Console.WriteLine("Invalid option.");
                return new User();
        }
    }
}
