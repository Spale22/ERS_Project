using Domain.Models;

namespace Domain.Repositories;

public interface ISalesCatalogRepository
{
    public bool AddSalesCatalog(SalesCatalog salesCatalog);
    public bool UpdateSalesCatalog(Guid catalogId, SalesCatalog newSalesCatalog);
    public bool DeleteSalesCatalog(Guid catalogId);
    public SalesCatalog GetSalesCatalogById(Guid catalogId);
    public bool AddRobotToSalesCatalog(Guid catalogId, Robot robot);
    public bool RemoveRobotFromSalesCatalog(Guid catalogId, Guid robotId);
}
