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
        Console.WriteLine("==============================================");
        Console.WriteLine("              ORDERS OVERVIEW                 ");
        Console.WriteLine("==============================================");

        List<Order> orders = service.GetAllOrders().ToList();
        if (orders == null || orders.Count == 0)
        {
            Console.WriteLine("No orders found.");
            Console.WriteLine("----------------------------------------------");
        }
        else
        {
            foreach (Order order in orders)
            {
                Console.WriteLine($"Order ID: {order.Id}");
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine($"{"Sale Type",-20}: {order.SaleType}");
                Console.WriteLine($"{"Payment Type",-20}: {order.PaymentType}");
                Console.WriteLine($"{"Destination",-20}: {order.DestinationAddress}");
                Console.WriteLine($"{"Total Value",-20}: {order.TotalValue}");
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine("Order Items:");
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine($"{"Robot ID",-36} | {"Amount",-6}");
                Console.WriteLine("----------------------------------------------");

                foreach (OrderItem item in order.OrderItems)
                {
                    Console.WriteLine(
                        $"{item.RobotId,-36} | {item.Amount,-6}"
                    );
                }

                Console.WriteLine("----------------------------------------------");
            }

        }

        Console.WriteLine("1 - Back to Main Menu");
        Console.WriteLine("2 - Logout");
        Console.WriteLine("\n----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";
        Console.WriteLine("----------------------------------------------");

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
