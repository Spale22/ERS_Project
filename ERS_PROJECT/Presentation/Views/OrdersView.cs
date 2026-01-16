using Domain.Models;
using Domain.Services;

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
        IEnumerable<Order> orders = service.GetAllOrders();
        if (orders == null)
        {
            Console.WriteLine("No orders found.");
        }
        else
        {
            foreach (Order order in orders)
            {
                Console.WriteLine($"Order ID: {order.Id}");
                Console.WriteLine($"Sale Type: {order.SaleType}");
                Console.WriteLine($"Payment Type: {order.PaymentType}");
                Console.WriteLine($"Destination Address: {order.DestinationAddress}");
                Console.WriteLine($"Payment Type: {order.TotalValue}");
                Console.WriteLine("Order Items:");
                Console.WriteLine("\n------------------------------------------------------");
                foreach (OrderItem item in order.OrderItems)
                {
                    Console.WriteLine($"\n- Robot Model: {item.Robot.Model}");
                    Console.WriteLine($"Amount: {item.Amount}");
                    Console.WriteLine("\n------------------------------------------------------");
                }
            }
        }

        Console.WriteLine("1 - Back to Main Menu");
        Console.WriteLine("2 - Logout");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";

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
    }
}
