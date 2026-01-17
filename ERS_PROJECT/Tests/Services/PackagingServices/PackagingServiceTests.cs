using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.PackagingServices;

namespace Tests.Services.PackagingServices;

[TestFixture]
public class PackagingServiceTests
{
    private Mock<IContainerRepository> _containerRepository;
    private Mock<IRobotRepository> _robotRepository;
    private Mock<IOrderRepository> _orderRepository;
    private Mock<ILogisticCenterRepository> _logisticCenterRepository;
    private Mock<IRobotAssemblyService> _robotAssemblyService;
    private Mock<ILoggerService> _loggerService;
    private PackagingService _packagingService;

    public PackagingServiceTests()
    {
        _containerRepository = new Mock<IContainerRepository>();
        _orderRepository = new Mock<IOrderRepository>();
        _robotAssemblyService = new Mock<IRobotAssemblyService>();
        _loggerService = new Mock<ILoggerService>();
        _robotRepository = new Mock<IRobotRepository>();
        _logisticCenterRepository = new Mock<ILogisticCenterRepository>();
        _packagingService = new PackagingService(_loggerService.Object, _robotAssemblyService.Object, _containerRepository.Object, _orderRepository.Object, _logisticCenterRepository.Object, _robotRepository.Object);
    }

    [SetUp]
    public void Setup()
    {
        _containerRepository = new Mock<IContainerRepository>();
        _orderRepository = new Mock<IOrderRepository>();
        _robotAssemblyService = new Mock<IRobotAssemblyService>();
        _loggerService = new Mock<ILoggerService>();
        _robotRepository = new Mock<IRobotRepository>();
        _logisticCenterRepository = new Mock<ILogisticCenterRepository>();
        _packagingService = new PackagingService(_loggerService.Object, _robotAssemblyService.Object, _containerRepository.Object, _orderRepository.Object, _logisticCenterRepository.Object, _robotRepository.Object);
    }

    [Test]
    public void PackageOrder_ValidOrderWithAvailableContainer_ReturnsTrue()
    {
        var logisticCenterId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItem = new OrderItem(robot.Id, 2);
        var orderItems = new List<OrderItem> { orderItem };
        var order = new Order("Test Address", SaleType.DistributorSale, PaymentType.Advance, orderItems);
        var availableContainer = new Container("Container1", "Test Address", logisticCenterId, ContainerStatus.Ready);
        var assembledRobots = new List<Robot> { robot, robot };

        _orderRepository
            .Setup(x => x.GetOrderById(order.Id))
            .Returns(order);

        _containerRepository
            .Setup(x => x.GetContainerFromLogisticCenterByStatus(logisticCenterId, ContainerStatus.Ready))
            .Returns(availableContainer);

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        _robotAssemblyService
            .Setup(x => x.GetAssembledRobots(robot, 2))
            .Returns(assembledRobots);

        _containerRepository
            .Setup(x => x.UpdateContainer(availableContainer.Id, It.IsAny<Container>()))
            .Returns(true);

        var result = _packagingService.PackageOrder(order.Id, logisticCenterId);

        Assert.That(result, Is.True);

        _loggerService.Verify(
            x => x.Log(LogType.INFO, $"[PackagingService] Successfully loaded robots into container with ID: {availableContainer.Id} for Logistic Center ID: {logisticCenterId}."),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, $"[PackagingService] Successfully retrieved 2 robots for Order ID: {order.Id}."),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, $"[PackagingService] Successfully loaded 2 robots into Container ID: {availableContainer.Id}."),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, $"[PackagingService] Order with ID {order.Id} has been packaged in Container ID: {availableContainer.Id}."),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, $"[PackagingService] Container ID: {availableContainer.Id} is now In Transit."),
            Times.Once
        );
    }

    [Test]
    public void PackageOrder_OrderNotFound_ReturnsFalse()
    {
        var orderId = Guid.NewGuid();
        var logisticCenterId = Guid.NewGuid();
        var emptyOrder = new Order();

        _orderRepository
            .Setup(x => x.GetOrderById(orderId))
            .Returns(emptyOrder);

        var result = _packagingService.PackageOrder(orderId, logisticCenterId);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, $"[PackagingService] Order with ID {orderId} not found."),
            Times.Once
        );
    }

    [Test]
    public void PackageOrder_NoAvailableContainer_CreatesNewContainer()
    {
        var logisticCenter = new LogisticCenter("Test Address", "Zone X", 10);
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItem = new OrderItem(robot.Id, 1);
        var orderItems = new List<OrderItem> { orderItem };
        var order = new Order("Test Address", SaleType.DistributorSale, PaymentType.Advance, orderItems);
        var assembledRobots = new List<Robot> { robot };
        var emptyContainer = new Container();

        _orderRepository
            .Setup(x => x.GetOrderById(order.Id))
            .Returns(order);

        _containerRepository
            .Setup(x => x.GetContainerFromLogisticCenterByStatus(logisticCenter.Id, ContainerStatus.Ready))
            .Returns(emptyContainer);

        _containerRepository
            .Setup(x => x.GetAllContainers())
            .Returns(new List<Container>());

        _containerRepository
            .Setup(x => x.AddContainer(It.IsAny<Container>()))
            .Returns(true);

        _logisticCenterRepository
            .Setup(x => x.AddContainerToLogisticCenter(logisticCenter.Id, It.IsAny<Guid>()))
            .Returns(true);

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        _robotAssemblyService
            .Setup(x => x.GetAssembledRobots(robot, 1))
            .Returns(assembledRobots);

        _containerRepository
            .Setup(x => x.UpdateContainer(It.IsAny<Guid>(), It.IsAny<Container>()))
            .Returns(true);

        var result = _packagingService.PackageOrder(order.Id, logisticCenter.Id);

        Assert.That(result, Is.True);

        _containerRepository.Verify(
            x => x.AddContainer(It.Is<Container>(c =>
                c.Label.StartsWith("Container") &&
                c.DestinationAddress == order.DestinationAddress &&
                c.LogisticCenterId == logisticCenter.Id &&
                c.ContainerStatus == ContainerStatus.InTransit
            )),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, It.Is<string>(s => s.StartsWith("[PackagingService] New Container created with ID:") && s.Contains($"for Logistic Center ID: {logisticCenter.Id}."))),
            Times.Once
        );
    }

    [Test]
    public void PackageOrder_NoRobotsInOrder_ReturnsFalse()
    {
        var logisticCenterId = Guid.NewGuid();
        var order = new Order("Test Address", SaleType.DistributorSale, PaymentType.Advance, new List<OrderItem>());
        var availableContainer = new Container("Container1", "Test Address", logisticCenterId, ContainerStatus.Ready);

        _orderRepository
            .Setup(x => x.GetOrderById(order.Id))
            .Returns(order);

        _containerRepository
            .Setup(x => x.GetContainerFromLogisticCenterByStatus(logisticCenterId, ContainerStatus.Ready))
            .Returns(availableContainer);

        var result = _packagingService.PackageOrder(order.Id, logisticCenterId);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, $"[PackagingService] There are no robots ordered in Order with ID {order.Id}."),
            Times.Once
        );
    }

    [Test]
    public void PackageOrder_RobotNotFound_ReturnsFalse()
    {
        var logisticCenterId = Guid.NewGuid();
        var robotId = Guid.NewGuid();
        var orderItem = new OrderItem(robotId, 1);
        var orderItems = new List<OrderItem> { orderItem };
        var order = new Order("Test Address", SaleType.DistributorSale, PaymentType.Advance, orderItems);
        var availableContainer = new Container("Container1", "Test Address", logisticCenterId, ContainerStatus.Ready);
        var emptyRobot = new Robot();

        _orderRepository
            .Setup(x => x.GetOrderById(order.Id))
            .Returns(order);

        _containerRepository
            .Setup(x => x.GetContainerFromLogisticCenterByStatus(logisticCenterId, ContainerStatus.Ready))
            .Returns(availableContainer);

        _robotRepository
            .Setup(x => x.GetRobotById(robotId))
            .Returns(emptyRobot);

        var result = _packagingService.PackageOrder(order.Id, logisticCenterId);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[PackagingService] Ordered robot model not defined"),
            Times.Once
        );
    }

    [Test]
    public void PackageOrder_ContainerUpdateFails_ReturnsFalse()
    {
        var logisticCenterId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItem = new OrderItem(robot.Id, 1);
        var orderItems = new List<OrderItem> { orderItem };
        var order = new Order("Test Address", SaleType.DistributorSale, PaymentType.Advance, orderItems);
        var availableContainer = new Container("Container1", "Test Address", logisticCenterId, ContainerStatus.Ready);
        var assembledRobots = new List<Robot> { robot };

        _orderRepository
            .Setup(x => x.GetOrderById(order.Id))
            .Returns(order);

        _containerRepository
            .Setup(x => x.GetContainerFromLogisticCenterByStatus(logisticCenterId, ContainerStatus.Ready))
            .Returns(availableContainer);

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        _robotAssemblyService
            .Setup(x => x.GetAssembledRobots(robot, 1))
            .Returns(assembledRobots);

        _containerRepository
            .Setup(x => x.UpdateContainer(availableContainer.Id, It.IsAny<Container>()))
            .Returns(false);

        var result = _packagingService.PackageOrder(order.Id, logisticCenterId);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[PackagingService] Failed to update Container in repository after loading robots."),
            Times.Once
        );
    }

    [Test]
    public void ShipContainer_ValidContainer_ReturnsTrue()
    {
        var container = new Container("TestContainer", "Test Address", Guid.NewGuid(), ContainerStatus.Ready);

        _containerRepository
            .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
            .Returns(true);

        var result = _packagingService.ShipContainer(container);

        Assert.That(result, Is.True);
        Assert.That(container.ContainerStatus, Is.EqualTo(ContainerStatus.InTransit));

        _loggerService.Verify(
            x => x.Log(LogType.INFO, $"[PackagingService] Container ID: {container.Id} is now In Transit."),
            Times.Once
        );
    }

    [Test]
    public void ShipContainer_UpdateFails_ReturnsFalse()
    {
        var container = new Container("TestContainer", "Test Address", Guid.NewGuid(), ContainerStatus.Ready);

        _containerRepository
            .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
            .Returns(false);

        var result = _packagingService.ShipContainer(container);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, $"[PackagingService] Failed to update Container ID: {container.Id} in repository to InTransit status."),
            Times.Once
        );
    }
}