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
        Console.WriteLine("\n==============================================");
        Console.WriteLine("                  CREATE ORDER                ");
        Console.WriteLine("==============================================");

        int input;

        Console.WriteLine("Choose a sale type:");
        Console.WriteLine("1 - Direct Sale");
        Console.WriteLine("2 - Distributor Sale");
        Console.Write("----------------------------------------------\nChoice: ");
        Int32.TryParse(Console.ReadLine(), out input);
        SaleType saleType = (SaleType)input;

        Console.WriteLine("\nChoose a payment type:");
        Console.WriteLine("1 - Advance");
        Console.WriteLine("2 - Leasing");
        Console.WriteLine("3 - Cash");
        Console.Write("----------------------------------------------\nChoice: ");
        Int32.TryParse(Console.ReadLine(), out input);
        PaymentType paymentType = (PaymentType)input;

        Console.WriteLine("\nChoose destination address:");
        Console.WriteLine("1 - Stuttgart Central");
        Console.WriteLine("2 - Berlin Warehouse");
        Console.WriteLine("3 - Munich Hub");
        Console.Write("----------------------------------------------\nChoice: ");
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

        Console.WriteLine("\nPress 'q' to finish adding items to the order.\n");

        List<OrderItem> items = new List<OrderItem>();
        string robotIdInput;
        while (true)
        {
            Console.Write("Robot Model Id: ");
            Guid robotId;
            robotIdInput = Console.ReadLine() ?? "";
            if (robotIdInput.ToLower() == "q")
                break;
            if (!Guid.TryParse(robotIdInput, out robotId))
            {
                Console.WriteLine("Invalid id format. Try again.");
                continue;
            }

            Console.Write("Amount: ");
            if (!int.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine("Invalid input for amount. Try again.");
                continue;
            }

            items.Add(new OrderItem(robotId, input));
            Console.WriteLine("Item added to order.\n");
        }

        try
        {
            if (service.CreateOrder(destinationAddress, paymentType, saleType, items))
                Console.WriteLine("\nOrder created successfully.");
            else
                Console.WriteLine("\nOrder creation failed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }

        Console.WriteLine("==============================================\n");
    }
    public void DisplayOrderMenu(ref User currentUser)
    {
        Console.WriteLine("\n==============================================");
        Console.WriteLine("                 ORDER MENU                   ");
        Console.WriteLine("==============================================");
        Console.WriteLine("1 - Create Order");
        Console.WriteLine("2 - Back to Main Menu");
        Console.WriteLine("3 - Logout");
        Console.WriteLine("\n----------------------------------------------");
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
    }
}
