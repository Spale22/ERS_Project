using Domain.Models;
using Presentation.Authentication;
using Presentation.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Views;

public class OperationalTechnicianView
{
    private readonly OrderMenu orderMenu;
    private readonly SalesCatalogView catalogMenu;
    private readonly Guid catalogId;

    public OperationalTechnicianView(OrderMenu orderMenu, SalesCatalogView salesCatalogView, Guid catalogId)
    {
        this.orderMenu = orderMenu;
        this.catalogMenu = salesCatalogView;
        this.catalogId = catalogId;
    }
    public void DisplayMainMenuForOperationalTechnician(ref User currentUser)
    {
        Console.WriteLine("\n=== Main Menu (Operational Technician) ===");
        Console.WriteLine("1 - View Catalog");
        Console.WriteLine("2 - Order Menu");
        Console.WriteLine("3 - Logout");
        Console.WriteLine("\n----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine()?.Trim() ?? "";
        Console.WriteLine("\n----------------------------------------------");


        switch (choice)
        {
            case "1":
                catalogMenu.DisplayCatalog(ref currentUser, catalogId);
                break;
            case "2":
                orderMenu.DisplayOrderMenu(ref currentUser);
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
