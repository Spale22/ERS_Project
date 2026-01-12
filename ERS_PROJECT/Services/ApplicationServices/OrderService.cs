using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.ApplicationServices;

public class OrderService : IOrderService
{
    IOrderRepository repo;
    ILoggerService logger;

    public OrderService(IOrderRepository orderRepository, ILoggerService log)
    {
        repo = orderRepository;
        logger = log;
    }

    public bool CreateOrder(string destinationAddress, PaymentType paymentType, SaleType saleType)
    {
        if (!Enum.IsDefined(typeof(PaymentType), paymentType) || !Enum.IsDefined(typeof(SaleType), saleType))
        {
            logger.Log(LogType.WARNING, "Selected payment or sale type is invalid");
            return false;
        }

        Order order = new Order(destinationAddress, saleType, paymentType);

        repo.AddOrder(order);

        logger.Log(LogType.INFO, "Order created successfully");
        return true;
    }

    public bool AddOrderItem(Guid orderId, Robot robot, int amount)
    {
        Order order = repo.GetOrderById(orderId);
        if (order == null || order.Id == Guid.Empty)
        {
            logger.Log(LogType.ERROR, "Selected order doesn't exist");
            return false;
        }

        OrderItem item = order.OrderItems.FirstOrDefault(i => i.Robot.Id == robot.Id) ?? new OrderItem();

        if (item.Amount != 0)
        {
            item.Amount += amount;
            logger.Log(LogType.INFO, "Order item updated successfully");
            return true;
        }
        else
        {
            item = new OrderItem
            {
                Robot = robot,
                Amount = amount
            };
        }

        repo.AddOrderItemToOrder(order.Id, item);

        logger.Log(LogType.INFO, "Order item successfully added to selected order");
        return true;
    }
}
