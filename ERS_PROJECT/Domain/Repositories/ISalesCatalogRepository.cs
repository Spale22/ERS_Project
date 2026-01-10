using Domain.Models;

namespace Domain.Repositories;

public interface ISalesCatalogRepository
{
    public bool AddSalesCatalog(SalesCatalog salesCatalog);
    public bool UpdateSalesCatalog(Guid id, SalesCatalog newSalesCatalog);
    public bool DeleteSalesCatalog(Guid id);
    public SalesCatalog GetSalesCatalogById(Guid id);
    public bool AddRobotToSalesCatalog(Guid id, Robot robot);
    public bool RemoveRobotFromSalesCatalog(Guid id, Robot robot);
}
