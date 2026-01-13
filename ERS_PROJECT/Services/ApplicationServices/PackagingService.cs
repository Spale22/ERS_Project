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

        Container availableContainer = containers.FirstOrDefault(c => c.ContainerStatus == ContainerStatus.Ready && c.LogisticCenterId == logisticCenterId) ?? new Container();

        if (availableContainer != null && availableContainer.Id != Guid.Empty)
            return availableContainer;

        availableContainer = new Container($"Container{++containerCounter}", order.DestinationAddress, logisticCenterId, ContainerStatus.Ready);

        if (!containerRepository.AddContainer(availableContainer))
        {
            logger.Log(LogType.ERROR, "Failed to add new Container to repository.");
            return new Container();
        }

        return availableContainer;
    }

    private List<Robot> GetOrderedRobots(Order order)
    {
        List<Robot> orderedRobots = new List<Robot>();
        foreach (OrderItem item in order.OrderItems)
        {
            List<Robot> robotsFromOrderItem = robotAssemblyService.GetAssembledRobots(item.Robot, item.Amount).ToList();
            foreach (Robot robot in robotsFromOrderItem)
                orderedRobots.Add(robot);
        }
        return orderedRobots;
    }

    private bool LoadRobotsInContainers(List<Robot> preapredRobots, Container container)
    {
        foreach (Robot robot in preapredRobots)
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
            logger.Log(LogType.ERROR, $"Thera are no robots ordered in Order with ID {orderId}.");
            return false;
        }

        if (!LoadRobotsInContainers(orderedRobots, container))
            return false;

        return ShipCointainer(container);
    }

    public bool ShipCointainer(Container container)
    {
        container.ContainerStatus = ContainerStatus.InTransit;
        if (!containerRepository.UpdateContainer(container.Id, container))
        {
            logger.Log(LogType.ERROR, $"Failed to update Container ID: {container.Id} in repository to InTransit status.");
            return false;
        }
        return true;
    }
}
