using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PresentationServices;

public class SalesCatalogViewService : ISalesCatalogViewService
{
    ISalesCatalogRepository repo;

    public SalesCatalogViewService(ISalesCatalogRepository repository)
    {
        repo = repository;
    }
    public SalesCatalog GetCatalogForPresentation(Guid catalogId)
    {
        try
        {
            return repo.GetSalesCatalogById(catalogId);
        }
        catch (Exception)
        {
            return new SalesCatalog();
        }
    }
}
