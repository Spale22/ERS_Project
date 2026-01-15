using Domain.Models;
using Domain.Services;

namespace Presentation.Views;

public class AdminUserView
{
    IAdminUserViewService service;

    public AdminUserView(IAdminUserViewService adminUserViewService)
    {
        service = adminUserViewService;
    }

    public void DisplayListOfActiveUsers()
    {
        List<User> users = service.GetAllActiveUsers().ToList();

        if (users == null || users.Count == 0)
        {
            Console.WriteLine("No active users found.");
        }
        else
        {
            Console.WriteLine("Active Users:");
            Console.WriteLine("\n------------------------------------------------------");
            foreach (User user in users)
            {
                Console.WriteLine($"\n- ID: {user.Id}");
                Console.WriteLine($"\n- Username: {user.UserName}");
                Console.WriteLine($"\n- Name: {user.Name} {user.LastName}");
                Console.WriteLine($"\n- Role: {user.Role}");
                Console.WriteLine("\n------------------------------------------------------");
            }
        }
    }
    public void DisplayAdminMenu(ref User currentUser)
    {
        while(true)
        {
            Console.WriteLine("\n================ Admin User Menu ================\n");
            Console.WriteLine("1 - List of Active Users");
            Console.WriteLine("2 - Back to Main Manu");
            Console.WriteLine("3 - Logout");
            Console.Write("Choice: ");
            string choice = Console.ReadLine() ?? "";
            switch (choice)
            {
                case "1":
                    DisplayListOfActiveUsers();
                    break;
                case "2":
                    return;
                case "3":
                    currentUser = new User();
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
