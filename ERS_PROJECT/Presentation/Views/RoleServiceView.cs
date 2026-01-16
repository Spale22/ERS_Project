using Domain.Enumerations;
using Domain.Models;
using Domain.Services;

namespace Presentation.Views;

public class RoleServiceView
{
    private readonly IRoleService roleService;

    public RoleServiceView(IRoleService roleService)
    {
        this.roleService = roleService;
    }

    public bool AssignRole(User loggedUser, Guid userId, UsersRole usersRole)
    {
        return roleService.AssignRole(loggedUser, userId, usersRole);
    }

    public void AssignRoleInteractive(User loggedUser)
    {
        Console.WriteLine("Assigning the roles");
        Console.WriteLine("\n----------------------------------------------\n");
        Console.WriteLine("Enter the user ID: ");

        string inputId = Console.ReadLine()?.Trim() ?? string.Empty;

        if (!Guid.TryParse(inputId, out Guid userId))
        {
            Console.WriteLine("Entered ID is invalid!");
            return;
        }

        Console.WriteLine("Choose the role: \n1. Chief Engineer\n2. Operational Technician");

        UsersRole newRole;
        string choice = Console.ReadLine()?.Trim() ?? string.Empty;

        if (choice == "1")
        {
            newRole = UsersRole.ChiefEngineer;
        }
        else if (choice == "2")
        {
            newRole = UsersRole.OperationalTechnician;
        }
        else
        {
            Console.WriteLine("The selected role does not exist!");
            return;
        }

        if (AssignRole(loggedUser, userId, newRole))
            Console.WriteLine("The role was successfully assigned.");
        else
            Console.WriteLine("The user does not exist or you don't have the rights for the action.");
        Console.WriteLine("\n----------------------------------------------");

    }
    public void DisplayRoleAssignmentMenu(ref User currentUser)
    {
        Console.WriteLine("\n================ Role Assignment Menu ================\n");
        Console.WriteLine("1 - Assign Role to User");
        Console.WriteLine("2 - Back to Main Menu");
        Console.WriteLine("3 - Logout");
        Console.WriteLine("\n----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";
        Console.WriteLine("\n----------------------------------------------");

        switch (choice)
        {
            case "1":
                AssignRoleInteractive(currentUser);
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
        Console.WriteLine("\n----------------------------------------------");
    }
}
