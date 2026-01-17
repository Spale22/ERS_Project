using Domain.Models;
using Domain.Services;

namespace Presentation.Views;

public class OrdersView
{
    private readonly ISalesService salesService;
    private readonly IOrderService orderService;
    public OrdersView(ISalesService _salesService, IOrderService _orederService)
    {
        salesService = _salesService;
        orderService = _orederService;
    }

    public void DisplayOrdersOverview(Guid catalogId, ref User currentUser)
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("              ORDERS OVERVIEW                 ");
        Console.WriteLine("==============================================");

        List<Order> orders = salesService.GetAllOrders().ToList();
        if (orders == null || orders.Count == 0)
        {
            Console.WriteLine("No orders found.");
            Console.WriteLine("----------------------------------------------");
        }
        else
        {
            int i = 1;
            foreach (Order order in orders)
            {
                Console.WriteLine($"Order ID: {i++}");
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine($"{"Sale Type",-20}: {order.SaleType}");
                Console.WriteLine($"{"Payment Type",-20}: {order.PaymentType}");
                Console.WriteLine($"{"Destination",-20}: {order.DestinationAddress}");
                Console.WriteLine($"{"Total Value",-20}: {order.TotalValue}");
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine("Order Items:");
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine($"{"Robot Model",-20} | {"Amount",-6}");
                Console.WriteLine("----------------------------------------------");

                foreach (OrderItem item in order.OrderItems)
                {
                        string robotModel = orderService.GetOrderedRobotModelName(item.RobotId);
                    Console.WriteLine($"{robotModel,-20} | {item.Amount,-6}");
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
