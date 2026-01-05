using Domain.Models;
using Domain.Services;
using Domain.Views;

namespace Presentation.Views;

public class SalesCatalogView : ISalesCatalogView
{
    ISalesCatalogViewService service;

    public SalesCatalogView(ISalesCatalogViewService salesCatalogViewService)
    {
        service = salesCatalogViewService;
    }

    public void DisplayCatalog(Guid catalogId)
    {
        SalesCatalog catalog = service.GetCatalogForPresentation(catalogId);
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
                Console.WriteLine($"\n- Payload Capacity (kg): {robot.PayloadCapacityKg}");
                Console.WriteLine($"\n- Final Assembly Date: {robot.FinalAssemblyDate.ToShortDateString()}");
                Console.WriteLine("\n------------------------------------------------------");
            }
        }
    }
}
