using Domain.Models;
using Presentation.Authentication;
using Presentation.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Views;

public class ChiefEngineerView
{
    private readonly OrderMenu orderMenu;
    private readonly OrdersView ordersView;
    private readonly SalesCatalogView catalogMenu;
    private readonly Guid catalogId;

    public ChiefEngineerView(OrderMenu orderMenu, OrdersView ordersView, SalesCatalogView catalogMenu, Guid catalogId)
    {
        this.orderMenu = orderMenu;
        this.ordersView = ordersView;
        this.catalogMenu = catalogMenu;
        this.catalogId = catalogId;
    }
    public void DisplayMainMenuForChiefEngineer(ref User currentUser)
    {
        Console.WriteLine("\n=== Main Menu (Chief Engineer) ===");
        Console.WriteLine("1 - View Orders");
        Console.WriteLine("2 - View Catalog");
        Console.WriteLine("3 - Order Menu");
        Console.WriteLine("4 - Logout");
        Console.WriteLine("\n----------------------------------------------");
        Console.Write("Choice: ");
        Console.WriteLine("\n----------------------------------------------");

        string choice = Console.ReadLine()?.Trim() ?? "";

        switch (choice)
        {
            case "1":
                ordersView.DisplayOrdersOverview(catalogId, ref currentUser);
                break;
            case "2":
                catalogMenu.DisplayCatalog(ref currentUser, catalogId);
                break;
            case "3":
                orderMenu.DisplayOrderMenu(ref currentUser);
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
