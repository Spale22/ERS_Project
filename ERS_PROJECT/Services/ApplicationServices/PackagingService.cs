using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.ApplicationServices;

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

    private Container GetReadyContainer(Order order, Guid logisticCenterId)
    {
        List<Container> containers = containerRepository.GetAllContainers().ToList();

        Container availableContainer = containers.FirstOrDefault(c => c.ContainerStatus == ContainerStatus.Ready && c.LogisticCenterId == logisticCenterId) ?? new Container();

        if (availableContainer != null && availableContainer.Id != Guid.Empty)
            return availableContainer;

        availableContainer = new Container($"Container{++containerCounter}", order.DestinationAddress, logisticCenterId, ContainerStatus.Ready);

        if (!containerRepository.AddContainer(availableContainer))
        {
            logger.Log(LogType.ERROR, "Failed to add new Container to repository.");
            return new Container();
        }

        if (!logisticCenterRepository.AddContainerToLogisticCenter(logisticCenterId, availableContainer.Id))
        {
            logger.Log(LogType.ERROR, "Failed to associate new Container with Logistic Center.");
            return new Container();
        }

        logger.Log(LogType.INFO, $"New Container created with ID: {availableContainer.Id} for Logistic Center ID: {logisticCenterId}.");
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
                logger.Log(LogType.ERROR, "Ordered robot model not defined");
                return new List<Robot>();
            }
            List<Robot> robotsFromOrderItem = robotAssemblyService.GetAssembledRobots(orderedRobot, item.Amount).ToList();
            foreach (Robot robot in robotsFromOrderItem)
                orderedRobots.Add(robot);
        }
        return orderedRobots;
    }

    private bool LoadRobotsInContainers(List<Robot> preparedRobots, Container container)
    {
        foreach (Robot robot in preparedRobots)
            container.RobotIds.Add(robot.Id);
        if (!containerRepository.UpdateContainer(container.Id, container))
        {
            logger.Log(LogType.ERROR, "Failed to update Container in repository after loading robots.");
            return false;
        }
        return true;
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

        if (container == null || container.Id == Guid.Empty)
            return false;

        List<Robot> orderedRobots = GetOrderedRobots(order);

        if (orderedRobots.Count == 0)
        {
            logger.Log(LogType.ERROR, $"There are no robots ordered in Order with ID {orderId}.");
            return false;
        }

        if (!LoadRobotsInContainers(orderedRobots, container))
            return false;

        return ShipContainer(container);
    }

    public bool ShipContainer(Container container)
    {
        container.ContainerStatus = ContainerStatus.InTransit;
        if (!containerRepository.UpdateContainer(container.Id, container))
        {
            logger.Log(LogType.ERROR, $"Failed to update Container ID: {container.Id} in repository to InTransit status.");
            return false;
        }
        logger.Log(LogType.INFO, $"Container ID: {container.Id} is now In Transit.");
        return true;
    }
}
