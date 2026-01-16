using Domain.Models;
using Domain.Services;

namespace Presentation.Views;

public class SalesCatalogView
{
    ISalesService service;

    public SalesCatalogView(ISalesService salesService)
    {
        service = salesService;
    }

    public void DisplayCatalog(ref User currentUser, Guid catalogId)
    {
        SalesCatalog catalog = service.GetCatalogForPresentation(catalogId);
        Console.WriteLine("\n================ Sales Catalog ================\n");

        if (catalog == null)
        {
            Console.WriteLine("Catalog not found.");
        }
        else if (catalog.Robots.Count == 0)
        {
            Console.WriteLine("No robots found in the catalog.");
        }
        else
        {
            Console.WriteLine($"Catalog ID: {catalog.CatalogId}");
            Console.WriteLine("Robots in Catalog:");
            Console.WriteLine("----------------------------------------------");
            foreach (Robot robot in catalog.Robots)
            {
                Console.WriteLine($"\n- ID: {robot.Id}");
                Console.WriteLine($"\n- Model: {robot.Model}");
                Console.WriteLine($"\n- Price: {robot.Price} $");
                Console.WriteLine($"\n- Purpose: {robot.Purpose.ToString()}");
                Console.WriteLine($"\n- Payload Capacity (kg): {robot.Payload}");
                Console.WriteLine($"\n- Final Assembly Date: {robot.FinalAssemblyDate.ToShortDateString()}");
                Console.WriteLine("----------------------------------------------");
            }
        }

        Console.WriteLine("1 - Back to Main Menu");
        Console.WriteLine("2 - Logout");
        Console.WriteLine("----------------------------------------------");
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
        Console.WriteLine("----------------------------------------------");
    }
}
