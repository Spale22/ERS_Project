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

    public void DisplayListOfActiveUsers(List<User> users)
    {
        Console.WriteLine("\n================ ACTIVE USERS =================\n");

        if (users == null || users.Count == 0)
        {
            Console.WriteLine("No active users found.");
            Console.WriteLine("==============================================\n");
        }
        else
        {
            Console.WriteLine(new string('=', 80));
            Console.WriteLine("{0,-5} | {1,-20} | {2,-25} | {3,-15}", "No.", "Username", "Name", "Role");
            Console.WriteLine(new string('-', 80));

            int i = 1;
            foreach (User user in users)
            {
                Console.WriteLine(
                    "{0,-5} | {1,-20} | {2,-25} | {3,-15}",
                    i,
                    user.UserName,
                    $"{user.Name} {user.LastName}",
                    user.Role
                );
                i++;
            }

            Console.WriteLine(new string('=',80) + "\n");
        }
    }
    public void DisplayAdminMenu(ref User currentUser)
    {
        List<User> users = adminUserViewService.GetAllActiveUsers().ToList();

        Console.WriteLine("\n==============================================");
        Console.WriteLine("               ADMIN USER MENU                ");
        Console.WriteLine("==============================================");
        Console.WriteLine("1 - List of Active Users");
        Console.WriteLine("2 - Assign Role to User");
        Console.WriteLine("3 - Logout");
        Console.WriteLine("\n----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";
        Console.WriteLine("----------------------------------------------");
        switch (choice)
        {
            case "1":
                DisplayListOfActiveUsers(users);
                break;
            case "2":
                roleService.AssignRoleInteractive(currentUser, users);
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
