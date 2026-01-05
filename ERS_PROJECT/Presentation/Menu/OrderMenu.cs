using Domain.Enumerations;
using Domain.Services;

namespace Presentation.Menu;

public class OrderMenu
{
    IOrderService service;

    public OrderMenu(IOrderService orderService)
    { 
        service = orderService;
    }

    public void CreateOrder()
    {
        int input;

        Console.WriteLine("Choose a sale type:");
        Console.WriteLine("1 - Direct Sale");
        Console.WriteLine("2 - Distributor Sale");

        Int32.TryParse(Console.ReadLine(), out input);
        SaleType saleType = (SaleType)input;

        Console.WriteLine("Choose a payment type:");
        Console.WriteLine("1 - Advance");
        Console.WriteLine("2 - Leasing");
        Console.WriteLine("3 - Cash");

        Int32.TryParse(Console.ReadLine(), out input);
        PaymentType paymentType = (PaymentType)input;

        try
        {
            bool orderCreated = service.CreateOrder(paymentType, saleType);
        }
        catch (Exception ex) 
        { 
            Console.WriteLine($"Error: {ex.Message}"); 
        }
    }
}
