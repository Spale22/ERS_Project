using Domain.Models;
using Domain.Services;
using Presentation.Authentication;

namespace Presentation.Views;

public class SalesCatalogView
{
    ISalesCatalogViewService service;

    public SalesCatalogView(ISalesCatalogViewService salesCatalogViewService)
    {
        service = salesCatalogViewService;
    }

    public void DisplayCatalog(ref User currentUser, Guid catalogId)
    {
        while (true)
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
                Console.WriteLine("\n------------------------------------------------------");
                foreach (Robot robot in catalog.Robots)
                {
                    Console.WriteLine($"\n- Model: {robot.Model}");
                    Console.WriteLine($"\n- Price: {robot.Price} $");
                    Console.WriteLine($"\n- Purpose: {robot.Purpose}");
                    Console.WriteLine($"\n- Payload Capacity (kg): {robot.Payload}");
                    Console.WriteLine($"\n- Final Assembly Date: {robot.FinalAssemblyDate.ToShortDateString()}");
                    Console.WriteLine("\n------------------------------------------------------");
                }
            }

            Console.WriteLine("1 - Back to Main Menu");
            Console.WriteLine("2 - Logout");
            Console.Write("Choice: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    return;

                case "2":
                    currentUser = new User();
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
