using Domain.Enumerations;
using Domain.Models;
using Domain.Services;
using Domain.Views;

namespace Presentation.Views;

public class RoleServiceView : IRoleServiceView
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

    public void DisplayRoleAssignmentMenu(User loggedUser)
    {
        Console.WriteLine("Assigning the roles");
        Console.WriteLine("\n------------------------------\n");
        Console.WriteLine("Enter the user ID: ");

        string inputId = Console.ReadLine()?.Trim() ?? string.Empty;

        if (!Guid.TryParse(inputId, out Guid userId))
        {
            Console.WriteLine("Entered ID is invalid!");
            return;
        }

        Console.WriteLine("Choose the role: 1. Chief Engineer or 2. Operational Technician");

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

    }
}
