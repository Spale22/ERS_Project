using Domain.Models;
using Domain.Services;

namespace Presentation.Views;

public class AdminUserView
{
    private readonly IAdminUserViewService adminUserViewService;
    private readonly RoleServiceView roleService;

    public AdminUserView(IAdminUserViewService adminUserViewService, RoleServiceView roleService)
    {
        this.adminUserViewService = adminUserViewService;
        this.roleService = roleService;
    }

    public void DisplayListOfActiveUsers()
    {
        List<User> users = adminUserViewService.GetAllActiveUsers().ToList();

        if (users == null || users.Count == 0)
        {
            Console.WriteLine("No active users found.");
        }
        else
        {
            Console.WriteLine("Active Users:");
            Console.WriteLine("\n----------------------------------------------");
            foreach (User user in users)
            {
                Console.WriteLine($"\n- ID: {user.Id}");
                Console.WriteLine($"\n- Username: {user.UserName}");
                Console.WriteLine($"\n- Name: {user.Name} {user.LastName}");
                Console.WriteLine($"\n- Role: {user.Role}");
                Console.WriteLine("\n----------------------------------------------");
            }
        }
    }
    public void DisplayAdminMenu(ref User currentUser)
    {
        Console.WriteLine("\n================ Admin User Menu ================\n");
        Console.WriteLine("1 - List of Active Users");
        Console.WriteLine("2 - Assign Role to User");
        Console.WriteLine("3 - Back to Main Menu");
        Console.WriteLine("4 - Logout");
        Console.WriteLine("\n----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";
        Console.WriteLine("\n----------------------------------------------");
        switch (choice)
        {
            case "1":
                DisplayListOfActiveUsers();
                break;
            case "2":
                roleService.AssignRoleInteractive(currentUser);
                break;
            case "3":
                break;
            case "4":
                currentUser = new User();
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
        Console.WriteLine("\n----------------------------------------------");
    }
}
