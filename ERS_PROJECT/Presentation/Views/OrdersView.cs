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

    public void DisplayOrdersOverview(Guid catalogId)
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
    }
}
