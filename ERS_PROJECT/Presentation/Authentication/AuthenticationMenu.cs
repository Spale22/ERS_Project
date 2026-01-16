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
        Console.WriteLine("\n----------------------------------------------");
        Console.WriteLine("1 - Login");
        Console.WriteLine("2 - Register");
        Console.WriteLine("0 - Exit");
        Console.WriteLine("\n----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";
        Console.WriteLine("\n----------------------------------------------");


        switch (choice)
        {
            case "1":
                if (userLoginUI.TryLogin(out User user))
                    return user;
                return new User();

            case "2":
                userRegistrationUI.TryRegister();
                return new User();

            case "0":
                return new User();
            default:
                Console.WriteLine("Invalid option.");
                return new User();
        }
    }
}
