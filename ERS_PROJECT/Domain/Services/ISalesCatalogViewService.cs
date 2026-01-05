using Domain.Models;

namespace Domain.Services;

public interface ISalesCatalogViewService
{
    public SalesCatalog GetCatalogForPresentation(Guid catalogId);
}
