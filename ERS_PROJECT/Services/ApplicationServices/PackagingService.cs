using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.ApplicationServices;

public class PackagingService : IPackagingService
{
    private readonly IContainerRepository containerRepository;
    private readonly IOrderRepository orderRepository;
    private readonly ILoggerService logger;
    private readonly IRobotAssemblyService robotAssemblyService;
    private static int containerCounter = 0;
    public PackagingService(ILoggerService _logger, IRobotAssemblyService _robotAssemblyService, IContainerRepository _containerRepository, IOrderRepository _orderRepository)
    {
        logger = _logger;
        robotAssemblyService = _robotAssemblyService;
        containerRepository = _containerRepository;
        orderRepository = _orderRepository;
    }

    private Container GetReadyContainer(Order order, Guid logisticCenterId)
    {
        List<Container> containers = containerRepository.GetAllContainers().ToList();

        Container availableContainer = containers.FirstOrDefault(c => c.ContainerStatus == ContainerStatus.Ready && c.LogisticCenterId == logisticCenterId) ??
            new Container($"Container{++containerCounter}", order.DestinationAddress, logisticCenterId, ContainerStatus.Ready);

        return availableContainer;
    }
    public bool PackageOrder(Guid orderId, Guid logisticCenterId)
    {
        Order order = orderRepository.GetOrderById(orderId);

        if (order == null || order.Id == Guid.Empty)
        {
            logger.Log(LogType.ERROR, $"Order with ID {orderId} not found.");
            return false;
        }

        Container container = GetReadyContainer(order, logisticCenterId);

        List<Robot> orderedRobots = new List<Robot>();
        foreach (OrderItem item in order.OrderItems)
        {
            List<Robot> robotsFromOrderItem = robotAssemblyService.GetAssembledRobots(item.Robot, item.Amount).ToList();
            foreach (Robot robot in robotsFromOrderItem)
                orderedRobots.Add(robot);
        }
        return true;
    }

    public bool ShipCointainer(Guid cointainerId)
    {
        throw new NotImplementedException();
    }
}
