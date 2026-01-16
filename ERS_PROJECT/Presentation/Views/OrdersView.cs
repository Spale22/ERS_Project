using Domain.Models;
using Domain.Services;
using Domain.Enumerations;

namespace Presentation.Views;

public class OrdersView
{
    ISalesService service;

    public OrdersView(ISalesService salesCatalogViewService)
    {
        service = salesCatalogViewService;
    }

    public void DisplayOrdersOverview(Guid catalogId, ref User currentUser)
    {
        List<Order> orders = service.GetAllOrders().ToList();
        if (orders == null || orders.Count == 0)
        {
            Console.WriteLine("No orders found.");
        }
        else
        {
            foreach (Order order in orders)
            { 
                Console.WriteLine($"-Order ID: {order.Id}");
                Console.WriteLine($"-Sale Type: {order.SaleType}");
                Console.WriteLine($"-Payment Type: {order.PaymentType.ToString()}");
                Console.WriteLine($"-Destination Address: {order.DestinationAddress}");
                Console.WriteLine($"-Total Value: {order.TotalValue}");
                Console.WriteLine("-Order Items:");
                Console.WriteLine("\n----------------------------------------------");
                foreach (OrderItem item in order.OrderItems)
                {
                    Console.WriteLine($"\n- Robot Model Id: {item.RobotId}");
                    Console.WriteLine($"Amount: {item.Amount}");
                    Console.WriteLine("\n----------------------------------------------");
                }
            }
        }

        Console.WriteLine("1 - Back to Main Menu");
        Console.WriteLine("2 - Logout");
        Console.WriteLine("\n----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";
        Console.WriteLine("\n----------------------------------------------");

        switch (choice)
        {
            case "1":
                break;

            case "2":
                currentUser = new User();
                break;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
        Console.WriteLine("\n----------------------------------------------");
    }
}
