using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PackagingServices;

public class PackagingService : IPackagingService
{
    private readonly IContainerRepository containerRepository;
    private readonly ILogisticCenterRepository logisticCenterRepository;
    private readonly IOrderRepository orderRepository;
    private readonly ILoggerService logger;
    private readonly IRobotAssemblyService robotAssemblyService;
    private readonly IRobotRepository robotRepository;
    private static int containerCounter = 0;
    public PackagingService(ILoggerService _logger, IRobotAssemblyService _robotAssemblyService, IContainerRepository _containerRepository, IOrderRepository _orderRepository, ILogisticCenterRepository _logisticCenterRepository, IRobotRepository _robotRepository)
    {
        logger = _logger;
        robotAssemblyService = _robotAssemblyService;
        containerRepository = _containerRepository;
        orderRepository = _orderRepository;
        robotRepository = _robotRepository;
        logisticCenterRepository = _logisticCenterRepository;
    }

    public bool PackageOrder(Guid orderId, Guid logisticCenterId)
    {
        Order order = orderRepository.GetOrderById(orderId);

        if (order == null || order.Id == Guid.Empty)
        {
            logger.Log(LogType.ERROR, $"[PackagingService] Order with ID {orderId} not found.");
            return false;
        }

        Container container = GetReadyContainer(order, logisticCenterId);

        if (container == null || container.Id == Guid.Empty)
        {
            logger.Log(LogType.ERROR, $"[PackagingService] Failed to retrieve or create a ready Container for Order ID: {orderId}.");
            return false;
        }

        List<Robot> orderedRobots = GetOrderedRobots(order);

        if (orderedRobots.Count == 0)
        {
            logger.Log(LogType.ERROR, $"[PackagingService] There are no robots ordered in Order with ID {orderId}.");
            return false;
        }

        if (!LoadRobotsInContainers(orderedRobots, container))
        {
            logger.Log(LogType.ERROR, $"[PackagingService] Failed to load robots into Container ID: {container.Id} for Order ID: {orderId}.");
            return false;
        }

        logger.Log(LogType.INFO, $"[PackagingService] Order with ID {orderId} has been packaged in Container ID: {container.Id}.");
        return ShipContainer(container);
    }

    public bool ShipContainer(Container container)
    {
        container.ContainerStatus = ContainerStatus.InTransit;
        if (!containerRepository.UpdateContainer(container.Id, container))
        {
            logger.Log(LogType.ERROR, $"[PackagingService] Failed to update Container ID: {container.Id} in repository to InTransit status.");
            return false;
        }
        logger.Log(LogType.INFO, $"[PackagingService] Container ID: {container.Id} is now In Transit.");
        return true;
    }

    private Container GetReadyContainer(Order order, Guid logisticCenterId)
    {
        List<Container> containers = containerRepository.GetAllContainers().ToList();

        Container availableContainer = containerRepository.GetContainerFromLogisticCenterByStatus(logisticCenterId, ContainerStatus.Ready);

        if (availableContainer != null && availableContainer.Id != Guid.Empty)
        {
            logger.Log(LogType.INFO, $"[PackagingService] Successfully loaded robots into container with ID: {availableContainer.Id} for Logistic Center ID: {logisticCenterId}.");
            return availableContainer;
        }

        availableContainer = new Container($"Container{++containerCounter}", order.DestinationAddress, logisticCenterId, ContainerStatus.Ready);

        if (!containerRepository.AddContainer(availableContainer))
        {
            logger.Log(LogType.ERROR, "[PackagingService] Failed to add new Container to repository.");
            return new Container();
        }

        if (!logisticCenterRepository.AddContainerToLogisticCenter(logisticCenterId, availableContainer.Id))
        {
            logger.Log(LogType.ERROR, "[PackagingService] Failed to associate new Container with Logistic Center.");
            return new Container();
        }

        logger.Log(LogType.INFO, $"[PackagingService] New Container created with ID: {availableContainer.Id} for Logistic Center ID: {logisticCenterId}.");
        return availableContainer;
    }

    private List<Robot> GetOrderedRobots(Order order)
    {
        List<Robot> orderedRobots = new List<Robot>();
        foreach (OrderItem item in order.OrderItems)
        {
            Robot orderedRobot = robotRepository.GetRobotById(item.RobotId);
            if (orderedRobot == null || orderedRobot.Id == Guid.Empty)
            {
                logger.Log(LogType.ERROR, "[PackagingService] Ordered robot model not defined");
                return new List<Robot>();
            }
            List<Robot> robotsFromOrderItem = robotAssemblyService.GetAssembledRobots(orderedRobot, item.Amount).ToList();
            foreach (Robot robot in robotsFromOrderItem)
                orderedRobots.Add(robot);
        }
        logger.Log(LogType.INFO, $"[PackagingService] Successfully retrieved {orderedRobots.Count} robots for Order ID: {order.Id}.");
        return orderedRobots;
    }

    private bool LoadRobotsInContainers(List<Robot> preparedRobots, Container container)
    {
        foreach (Robot robot in preparedRobots)
            container.RobotIds.Add(robot.Id);
        if (!containerRepository.UpdateContainer(container.Id, container))
        {
            logger.Log(LogType.ERROR, "[PackagingService] Failed to update Container in repository after loading robots.");
            return false;
        }
        logger.Log(LogType.INFO, $"[PackagingService] Successfully loaded {preparedRobots.Count} robots into Container ID: {container.Id}.");
        return true;
    }
}
