using Domain.Enumerations;
using Domain.Models;
using Domain.Services;

namespace Presentation.Views;

public class RoleServiceView
{
    private readonly IRoleService roleService;

    public RoleServiceView(IRoleService _roleService)
    {
        roleService = _roleService;
    }

    public bool AssignRole(User loggedUser, Guid userId, UsersRole usersRole)
    {
        return roleService.AssignRole(loggedUser, userId, usersRole);
    }

    public void AssignRoleInteractive(User loggedUser, List<User> users)
    {
        Console.WriteLine("\n==============================================");
        Console.WriteLine("              ROLE ASSIGNMENT                 ");
        Console.WriteLine("==============================================");

        Console.Write("Enter User ID: ");

        int input;
        if (!int.TryParse(Console.ReadLine(), out input) || input > users.Count)
        {
            Console.WriteLine("Entered ID is invalid!");
            Console.WriteLine("----------------------------------------------");
            return;
        }

        Console.WriteLine("\nChoose the role:");
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine("1 - Chief Engineer");
        Console.WriteLine("2 - Operational Technician");
        Console.WriteLine("----------------------------------------------");

        Console.Write("Choice: ");
        string choice = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.WriteLine("----------------------------------------------");


        UsersRole newRole;
        switch (choice)
        {
            case "1":
                newRole = UsersRole.ChiefEngineer;
                break;
            case "2":
                newRole = UsersRole.OperationalTechnician;
                break;
            default:
                Console.WriteLine("The selected role does not exist!");
                Console.WriteLine("----------------------------------------------");
                return;
        }

        Console.WriteLine("----------------------------------------------");
        if (AssignRole(loggedUser, users[input - 1].Id, newRole))
            Console.WriteLine("The role was successfully assigned.");
        else
            Console.WriteLine("The user does not exist or you don't have the rights for the action.");
        Console.WriteLine("==============================================");
    }
    public void DisplayRoleAssignmentMenu(ref User currentUser, List<User> users)
    {
        Console.WriteLine("\n==============================================");
        Console.WriteLine("          ROLE ASSIGNMENT MENU                ");
        Console.WriteLine("==============================================");
        Console.WriteLine("1 - Assign role to user");
        Console.WriteLine("2 - Back to main menu");
        Console.WriteLine("3 - Logout");
        Console.WriteLine("----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("----------------------------------------------");


        switch (choice)
        {
            case "1":
                AssignRoleInteractive(currentUser, users);
                break;
            case "2":
                break;
            case "3":
                currentUser = new User();
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
}
