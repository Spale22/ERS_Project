using Domain.Enumerations;
using Domain.Models;
using Domain.Services;

namespace Presentation.Authentication;

public class UserRegistrationUI
{
    private readonly IUserRegistrationService registrationService;

    public UserRegistrationUI(IUserRegistrationService _registrationService)
    {
        registrationService = _registrationService;
    }

    public bool TryRegister()
    {

        Console.WriteLine("\n==============================================");
        Console.WriteLine("           NEW USER REGISTRATION              ");
        Console.WriteLine("==============================================");
        
        Console.Write("Username: ");
        string username = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Password: ");
        string password = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Lastname: ");
        string lastname = Console.ReadLine()?.Trim() ?? "";

        User newUser = new User(username, password, name, lastname, UsersRole.Unknown);

        (bool success, User registeredUser) = registrationService.Registration(newUser);

        if (success)
        {
            Console.WriteLine($"User: {registeredUser.UserName} has been successfully registered");
            Console.WriteLine("==============================================\n");
            return true;
        }
        else
        {
            Console.WriteLine("Error: Registration failed or username already exists.");
            Console.WriteLine("==============================================\n");
            return false;
        }
    }
}
