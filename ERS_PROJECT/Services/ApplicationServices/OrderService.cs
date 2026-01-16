using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.ApplicationServices;

public class OrderService : IOrderService
{
    private readonly IOrderRepository orderRepository;
    private readonly IRobotRepository robotRepository;
    private readonly ILoggerService logger;

    public OrderService(IOrderRepository _orderRepository, ILoggerService log, IRobotRepository _robotRepository)
    {
        orderRepository = _orderRepository;
        logger = log;
        robotRepository = _robotRepository;
    }

    public bool CreateOrder(string destinationAddress, PaymentType paymentType, SaleType saleType, List<OrderItem> items)
    {
        if (!Enum.IsDefined(typeof(PaymentType), paymentType) || !Enum.IsDefined(typeof(SaleType), saleType))
        {
            logger.Log(LogType.WARNING, "Selected payment or sale type is invalid");
            return false;
        }

        Order order = new Order(destinationAddress, saleType, paymentType, items);

        foreach (OrderItem item in items)
        {
            Robot robot = robotRepository.GetRobotById(item.RobotId);

            if (robot == null || robot.Id == Guid.Empty)
            {
                logger.Log(LogType.ERROR, "Ordered robot not found");
                return false;
            }

            order.TotalValue += robot.Price * item.Amount;
        }

        orderRepository.AddOrder(order);

        logger.Log(LogType.INFO, "Order created successfully");
        return true;
    }
}
