using Domain.Enumerations;
using Domain.Models;
using Domain.Services;

namespace Presentation.Menu;

public class OrderMenu
{
    private readonly IOrderService service;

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

        Console.WriteLine("Choose destination address:");
        Console.WriteLine("1 - Stuttgart Central");
        Console.WriteLine("2 - Berlin Warehouse");
        Console.WriteLine("3 - Munich Hub");
        Int32.TryParse(Console.ReadLine(), out input);
        string destinationAddress;
        switch (input)
        {
            case 1:
                destinationAddress = "Stuttgart Central";
                break;
            case 2:
                destinationAddress = "Berlin Warehouse";
                break;
            case 3:
                destinationAddress = "Munich Hub";
                break;
            default:
                destinationAddress = "Stuttgart Central";
                break;
        }
        
        Console.WriteLine($"Press 'q' to place order");

        List<OrderItem> items = new List<OrderItem>();
        string robotIdInput;
        while (true)
        {
            Console.WriteLine("Robot Model Id: ");
            Guid robotId;
            robotIdInput = Console.ReadLine() ?? "";
            if (robotIdInput == "q")
                break;
            if (!Guid.TryParse(robotIdInput, out robotId))
            {
                Console.WriteLine("Invalid id format");
                continue;
            }

            Console.WriteLine("Amount: ");
            if (!int.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine("Invalid input for amount");
                continue;
            }

            items.Add(new OrderItem(robotId, input));
        }
        try
        {
            if (service.CreateOrder(destinationAddress, paymentType, saleType, items))
                Console.WriteLine("Order created successfully.");
            else
                Console.WriteLine("Order creation failed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        
        Console.WriteLine("----------------------------------------------");
    }
    public void DisplayOrderMenu(ref User currentUser)
    {
        Console.WriteLine("\n================ Order Menu ================\n");
        Console.WriteLine("1 - Create Order");
        Console.WriteLine("2 - Back to Main Menu");
        Console.WriteLine("3 - Logout");
        Console.WriteLine("----------------------------------------------");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";
        Console.WriteLine("----------------------------------------------");

        switch (choice)
        {
            case "1":
                CreateOrder();
                break;
            case "2":
                break;
            case "3":
                currentUser = new User();
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
        Console.WriteLine("----------------------------------------------");
    }
}
