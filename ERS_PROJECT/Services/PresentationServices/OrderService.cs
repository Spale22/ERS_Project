using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PresentationServices;

public class OrderService : IOrderService
{
    IOrderRepository repo;
    ILoggerService logger;

    public OrderService(IOrderRepository orderRepository, ILoggerService log)
    {
        repo = orderRepository;
        logger = log;
    }

    public bool CreateOrder(PaymentType paymentType, SaleType saleType)
    {
        if (!Enum.IsDefined(typeof(PaymentType), paymentType) || !Enum.IsDefined(typeof(SaleType), saleType))
        {
            logger.Log(LogType.WARNING, "Selected payment or sale type is invalid");
            return false;
        }

        Order order = new Order(saleType, paymentType);

        repo.AddOrder(order);

        logger.Log(LogType.INFO, "Order created successfully");
        return true;
    }
}
