using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.OrderServices;

public class SalesService : ISalesService
{
    IOrderRepository orderRepository;
    ISalesCatalogRepository catalogRepository;
    ILoggerService logger;

    public SalesService(IOrderRepository _orderRepository, ISalesCatalogRepository _catalogRepository, ILoggerService log)
    {
        orderRepository = _orderRepository;
        catalogRepository = _catalogRepository;
        logger = log;
    }

    public IEnumerable<Order> GetAllOrders()
    {
        logger.Log(LogType.INFO, "[SalesService] Orders retrieved successfully");
        return orderRepository.GetAllOrders();
    }

    public SalesCatalog GetCatalogForPresentation(Guid catalogId)
    {
        try
        {
            SalesCatalog catalog = catalogRepository.GetSalesCatalogById(catalogId);

            logger.Log(LogType.INFO, "[SalesService] Sales catalog retrieved successfully");
            return catalog;
        }
        catch (Exception)
        {
            logger.Log(LogType.ERROR, "[SalesService] Sales catalog with selected ID doesn't exist");
            return new SalesCatalog();
        }
    }
}
