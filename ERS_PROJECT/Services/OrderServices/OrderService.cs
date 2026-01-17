using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.OrderServices;

public class OrderService : IOrderService
{
    private readonly IOrderRepository orderRepository;
    private readonly ILogisticCenterRepository logisticCenterRepository;
    private readonly IRobotRepository robotRepository;
    private readonly ILoggerService logger;
    private readonly IPackagingService packagingService;
    private readonly ILogisticsService logisticService;

    public OrderService(IOrderRepository _orderRepository, IRobotRepository _robotRepository, ILogisticCenterRepository _logisticCenterRepository, ILoggerService _logger, IPackagingService _packagingService, ILogisticsService _logisticService)
    {
        orderRepository = _orderRepository;
        robotRepository = _robotRepository;
        logisticCenterRepository = _logisticCenterRepository;
        logger = _logger;
        packagingService = _packagingService;
        logisticService = _logisticService;
    }

    public bool CreateOrder(string destinationAddress, PaymentType paymentType, SaleType saleType, List<OrderItem> items)
    {
        if (!Enum.IsDefined(typeof(PaymentType), paymentType) || !Enum.IsDefined(typeof(SaleType), saleType))
        {
            logger.Log(LogType.WARNING, "[OrderService] Selected payment or sale type is invalid");
            return false;
        }

        Order order = new Order(destinationAddress, saleType, paymentType, items);

        foreach (OrderItem item in items)
        {
            Robot robot = robotRepository.GetRobotById(item.RobotId);

            if (robot == null || robot.Id == Guid.Empty)
            {
                logger.Log(LogType.ERROR, "[OrderService] Ordered robot not found");
                return false;
            }

            order.TotalValue += robot.Price * item.Amount;
        }

        if (!orderRepository.AddOrder(order))
        {
            logger.Log(LogType.ERROR, "[OrderService] Failed to add new Order to repository.");
            return false;
        }

        logger.Log(LogType.INFO, "[OrderService] Order created successfully.");

        LogisticCenter center = logisticCenterRepository.GetLogisticCenterByName(destinationAddress);

        if (center.Id == Guid.Empty)
        {
            logger.Log(LogType.ERROR, "[OrderService] No logistic center found for the given destination address.");
            return false;
        }

        if (!packagingService.PackageOrder(order.Id, center.Id))
        {
            logger.Log(LogType.ERROR, "[OrderService] Failed to package the order.");
            return false;
        }
        logger.Log(LogType.INFO, "[OrderService] Order packaged and shipped successfully.");

        if (!logisticService.DeliverContainers(1))
        {
            logger.Log(LogType.ERROR, "[OrderService] Failed to deliver container.");
            return false;
        }

        logger.Log(LogType.INFO, "[OrderService] Container delivered successfully.");
        return true;
    }

    public string GetOrderedRobotModelName(Guid robotId)
    {
        Robot robot = robotRepository.GetRobotById(robotId);
        if (robot == null || robot.Id == Guid.Empty)
        {
            logger.Log(LogType.WARNING, "[OrderService] Robot not found for the given ID.");
            return string.Empty;
        }

        return robot.Model;
    }
}
