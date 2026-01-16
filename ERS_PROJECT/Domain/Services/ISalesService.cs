using Domain.Models;

namespace Domain.Services;

public interface ISalesService
{
    public IEnumerable<Order> GetAllOrders();
    public SalesCatalog GetCatalogForPresentation(Guid catalogId);
}
