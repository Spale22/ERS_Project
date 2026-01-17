using Domain.Models;
using Presentation.Menu;

namespace Presentation.Views;

public class ChiefEngineerView
{
    private readonly OrderMenu orderMenu;
    private readonly OrdersView ordersView;
    private readonly SalesCatalogView catalogMenu;
    private readonly Guid catalogId;

    public ChiefEngineerView(OrderMenu _orderMenu, OrdersView _ordersView, SalesCatalogView _catalogMenu, Guid _catalogId)
    {
        orderMenu = _orderMenu;
        ordersView = _ordersView;
        catalogMenu = _catalogMenu;
        catalogId = _catalogId;
    }
    public void DisplayMainMenuForChiefEngineer(ref User currentUser)
    {
        Console.WriteLine("\n==============================================");
        Console.WriteLine("             MAIN MENU - CHIEF ENGINEER       ");
        Console.WriteLine("==============================================");
        Console.WriteLine("1 - View Orders");
        Console.WriteLine("2 - View Catalog");
        Console.WriteLine("3 - Order Menu");
        Console.WriteLine("4 - Logout");
        Console.WriteLine("----------------------------------------------");
        Console.Write("Choice: ");

        string choice = Console.ReadLine()?.Trim() ?? "";
        Console.WriteLine("----------------------------------------------");

        switch (choice)
        {
            case "1":
                ordersView.DisplayOrdersOverview(catalogId, ref currentUser);
                break;
            case "2":
                catalogMenu.DisplayCatalogMenu(ref currentUser, catalogId);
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
    }
}
