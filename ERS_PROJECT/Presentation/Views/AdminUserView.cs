using Domain.Models;
using Domain.Services;
using Domain.Views;

namespace Presentation.Views;

public class AdminUserView : IAdminUserView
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
}
