using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.ApplicationServices;

public class SalesService
{
    IOrderRepository orderRepository;
    ILoggerService logger;

    public SalesService(IOrderRepository _orderRepository, ILoggerService log)
    {
        orderRepository = _orderRepository;
        logger = log;
    }

    public IEnumerable<Order> GetAllOrders()
    {
        logger.Log(LogType.INFO, "Orders retrieved successfully");
        return orderRepository.GetAllOrders();
    }
}
