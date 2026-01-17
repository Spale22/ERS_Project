using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.ApplicationServices;

public class OrderService : IOrderService
{
    private readonly IOrderRepository orderRepository;
    private readonly ILogisticCenterRepository logisticCenterRepository;
    private readonly IRobotRepository robotRepository;
    private readonly ILoggerService logger;
    private readonly IPackagingService packagingService;

    public OrderService(IOrderRepository _orderRepository, IRobotRepository _robotRepository, ILogisticCenterRepository _logisticCenterRepository, ILoggerService log, IPackagingService _packagingService)
    {
        orderRepository = _orderRepository;
        robotRepository = _robotRepository;
        logisticCenterRepository = _logisticCenterRepository;
        logger = log;
        packagingService = _packagingService;
    }

    private Guid GetLogisticCenterId(string destinationAddress)
    {
        List<LogisticCenter> centers = logisticCenterRepository.GetAllLogisticCenters().ToList();
        LogisticCenter center = centers.FirstOrDefault(c => c.Name.Equals(destinationAddress)) ?? new LogisticCenter();
        return center.Id;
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

        if (!orderRepository.AddOrder(order))
        {
            logger.Log(LogType.ERROR, "Failed to add new Order to repository.");
            return false;
        }

        logger.Log(LogType.INFO, "Order created successfully");

        Guid logisticCenterId = GetLogisticCenterId(destinationAddress);
        if (logisticCenterId == Guid.Empty)
        {
            logger.Log(LogType.ERROR, "No logistic center found for the given destination address.");
            return false;
        }

        if (!packagingService.PackageOrder(order.Id, logisticCenterId))
        {
            logger.Log(LogType.ERROR, "Failed to package the order.");
            return false;
        }
        logger.Log(LogType.INFO, "Order packaged and shipped successfully");
        return true;
    }
}
