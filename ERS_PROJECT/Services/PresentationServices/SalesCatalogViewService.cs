using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PresentationServices;

public class SalesCatalogViewService : ISalesCatalogViewService
{
    ISalesCatalogRepository repo;
    ILoggerService logger;

    public SalesCatalogViewService(ISalesCatalogRepository repository, ILoggerService log)
    {
        repo = repository;
        logger = log;
    }
    public SalesCatalog GetCatalogForPresentation(Guid catalogId)
    {
        try
        {
            SalesCatalog catalog = repo.GetSalesCatalogById(catalogId);

            logger.Log(LogType.INFO, "Sales catalog retrieved successfully");
            return catalog;
        }
        catch (Exception)
        {
            logger.Log(LogType.ERROR, "Sales catalog with selected ID doesn't exist");
            return new SalesCatalog();
        }
    }
}
