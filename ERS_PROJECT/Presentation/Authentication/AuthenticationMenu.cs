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
        while (true)
        {
            Console.WriteLine("1 - Login");
            Console.WriteLine("2 - Register");
            Console.WriteLine("0 - Exit");

            Console.Write("Choice: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    if (userLoginUI.TryLogin(out User user))
                        return user;
                    break;

                case "2":
                    userRegistrationUI.TryRegister();
                    break;

                case "0":
                    return new User();
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
