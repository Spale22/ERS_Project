using Domain.Models;
using Domain.Services;

namespace Presentation.Views;

public class SalesCatalogView
{
    private readonly ISalesService salesService;

    public SalesCatalogView(ISalesService _salesService)
    {
        salesService = _salesService;
    }

    public void DisplayCatalog(Guid catalogId)
    {
        SalesCatalog catalog = salesService.GetCatalogForPresentation(catalogId);
        Console.WriteLine("\n================ Sales Catalog ===============\n");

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
            Console.WriteLine("Robots in Catalog:");
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("================================================================================================");
            Console.WriteLine(
                $"{"ID",-6} | {"Model",-20} | {"Price ($)",-12} | {"Purpose",-15} | {"Payload (kg)",-14} | {"Assembly Date",-15}"
            );
            Console.WriteLine("------------------------------------------------------------------------------------------------");

            int i = 0;
            foreach (Robot robot in catalog.Robots)
            {
                i++;
                Console.WriteLine(
                    $"{i,-6} | " +
                    $"{robot.Model,-20} | " +
                    $"{robot.Price,-12} | " +
                    $"{robot.Purpose,-15} | " +
                    $"{robot.Payload,-14} | " +
                    $"{robot.FinalAssemblyDate.ToShortDateString(),-15}"
                );
            }

            Console.WriteLine("================================================================================================\n");
        }
    }
    public void DisplayCatalogMenu(ref User currentUser, Guid catalogId)
    {
        DisplayCatalog(catalogId);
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
