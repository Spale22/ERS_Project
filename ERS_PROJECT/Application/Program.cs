using Services.PresentationServices;
using Database.Repositories;
using Database.Database;
using Presentation.Views;

namespace Application;

public class Program
{
    public static void Main(string[] args)
    {
        InMemoryDatabase database = new InMemoryDatabase();
        SalesCatalogRepository catalogRepository = new SalesCatalogRepository(database);
        SalesCatalogViewService catalogViewService = new SalesCatalogViewService(catalogRepository);
        SalesCatalogView catalogView = new SalesCatalogView(catalogViewService);
        catalogView.DisplayCatalog(Guid.NewGuid());
    }
}