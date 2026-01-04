using Domain.Models;

namespace Domain.Repositories;

public interface ISalesCatalogRepository
{
    public bool AddSalesCatalog(SalesCatalog salesCatalog);
    public bool UpdateSalesCatalog(Guid id);
    public bool DeleteSalesCatalog(Guid id);
    public SalesCatalog GetSalesCatalogById(Guid id);
}
