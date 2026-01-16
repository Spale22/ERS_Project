using Domain.Enumerations;
using Domain.Models;
using Presentation.Authentication;
using Presentation.Views;

namespace Presentation.Menu;

public class MainMenu
{
    private readonly AuthenticationMenu authMenu;
    private readonly OrderMenu orderMenu;
    private readonly SalesCatalogView catalogMenu;
    private readonly RoleServiceView roleServiceView;
    private readonly AdminUserView adminUserView;
    private readonly Guid catalogId;

    public MainMenu(AuthenticationMenu authMenu, OrderMenu orderMenu, SalesCatalogView catalogMenu, RoleServiceView roleServiceView, AdminUserView adminUserView, Guid catalogId)
    {
        this.authMenu = authMenu;
        this.orderMenu = orderMenu;
        this.catalogMenu = catalogMenu;
        this.roleServiceView = roleServiceView;
        this.adminUserView = adminUserView;
        this.catalogId = catalogId;
    }

    public void Run()
    {
        User currentUser = new User();

        while (true)
        {
            if (string.IsNullOrEmpty(currentUser.UserName))
            {
                currentUser = authMenu.DisplayAuthentication();

                if (string.IsNullOrEmpty(currentUser.UserName))
                    break;
            }

            Console.WriteLine($"\nLogged in as: {currentUser.UserName} ({currentUser.Role})");

            if (currentUser.Role == UsersRole.ChiefEngineer)
            {
                Console.WriteLine("\n=== Main Menu (Chief Engineer) ===");
                Console.WriteLine("1 - View Orders");
                Console.WriteLine("2 - View Catalog");
                Console.WriteLine("3 - Assign Role");
                Console.WriteLine("4 - Logout");
                Console.Write("Choice: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        orderMenu.DisplayOrderMenu(ref currentUser);
                        break;
                    case "2":
                        catalogMenu.DisplayCatalog(ref currentUser, catalogId);
                        break;
                    case "3":
                        roleServiceView.DisplayRoleAssignmentMenu(ref currentUser);
                        break;
                    case "4":
                        currentUser = new User();
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            else if (currentUser.Role == UsersRole.OperationalTechnician)
            {
                Console.WriteLine("\n=== Main Menu (Operational Technician) ===");
                Console.WriteLine("1 - View Catalog");
                Console.WriteLine("2 - Logout");
                Console.Write("Choice: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        catalogMenu.DisplayCatalog(ref currentUser, catalogId);
                        break;
                    case "2":
                        currentUser = new User();
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            else if (currentUser.Role == UsersRole.Administrator)
            {
                Console.WriteLine("\n=== Main Menu (Admin) ===");
                Console.WriteLine("1 - Admin User Menu");
                Console.WriteLine("2 - Logout");
                Console.Write("Choice: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        adminUserView.DisplayAdminMenu(ref currentUser);
                        break;
                    case "2":
                        currentUser = new User();
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Unknown role. Logging out.");
                currentUser = new User();
            }
        }
    }
}
