using Domain.Enumerations;
using Domain.Models;
using Domain.Services;
using Presentation.Views;

namespace Presentation.Menu;

public class OrderMenu
{
    private readonly IOrderService orderService;
    private readonly ISalesService salesService;
    private readonly Guid salesCatalogId;
    public OrderMenu(IOrderService _orderService, ISalesService _salesService, Guid _salesCatalogId)
    {
        orderService = _orderService;
        salesService = _salesService;
        salesCatalogId = _salesCatalogId;
    }

    public void CreateOrder()
    {
        Console.WriteLine("\n==============================================");
        Console.WriteLine("                  CREATE ORDER                ");
        Console.WriteLine("==============================================");

        int input = 0;

        while (input < 1 || input > 2)
        {
            Console.WriteLine("Choose a sale type:");
            Console.WriteLine("1 - Direct Sale");
            Console.WriteLine("2 - Distributor Sale");
            Console.WriteLine("----------------------------------------------");
            Console.Write("Choice: ");
            if (!Int32.TryParse(Console.ReadLine(), out input) || input < 1 || input > 2)
            {
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine("Invalid option choice. Try again.");
            }
            Console.WriteLine("----------------------------------------------");
        }

        SaleType saleType = (SaleType)input;

        input = 0;

        while (input < 1 || input > 3)
        {
            Console.WriteLine("\nChoose a payment type:");
            Console.WriteLine("1 - Advance");
            Console.WriteLine("2 - Leasing");
            Console.WriteLine("3 - Cash");
            Console.WriteLine("----------------------------------------------");
            Console.Write("Choice: ");
            if (!Int32.TryParse(Console.ReadLine(), out input) || input < 1 || input > 3)
            {
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine("Invalid option choice. Try again.");
            }
            Console.WriteLine("----------------------------------------------");
        }

        PaymentType paymentType = (PaymentType)input;

        string destinationAddress = string.Empty;

        while (destinationAddress == string.Empty)
        {
            Console.WriteLine("\nChoose destination address:");
            Console.WriteLine("1 - Stuttgart Central");
            Console.WriteLine("2 - Berlin Warehouse");
            Console.WriteLine("3 - Munich Hub");
            Console.WriteLine("----------------------------------------------");
            Console.Write("Choice: ");
            Int32.TryParse(Console.ReadLine(), out input);
            Console.WriteLine("----------------------------------------------");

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
                    Console.WriteLine("Invalid option choice. Try again.");
                    destinationAddress = string.Empty;
                    break;
            }
        }

        SalesCatalogView salesCatalogView = new SalesCatalogView(salesService);
        salesCatalogView.DisplayCatalog(salesCatalogId);
        SalesCatalog catalog = salesService.GetCatalogForPresentation(salesCatalogId);
        List<Robot> robots = catalog.Robots;

        Console.WriteLine("\nPress 'q' to finish adding items to the order.\n");

        List<OrderItem> items = new List<OrderItem>();
        string robotIdInput;
        while (true)
        {
            Console.Write("Robot Model Id: ");
            int robotId;
            robotIdInput = Console.ReadLine() ?? "";
            if (robotIdInput.ToLower() == "q")
                break;
            if (!int.TryParse(robotIdInput, out robotId) || robotId > robots.Count || robotId < 1)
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

            items.Add(new OrderItem(robots[robotId - 1].Id, input));
            Console.WriteLine("Item added to order.\n");
        }

        try
        {
            if (orderService.CreateOrder(destinationAddress, paymentType, saleType, items))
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
    }
}
