using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.ApplicationServices;

namespace Tests.Services.ApplicationServices;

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
        var orderItem = new OrderItem { RobotId = robot.Id, Amount = 2 };

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);
        _robotRepository
            .Setup(x => x.AddRobot(robot))
            .Returns(true);

        var orderItems = new List<OrderItem> { orderItem };
        var order = new Order("Test Address", SaleType.DistributorSale, PaymentType.Advance, orderItems);

        var availableContainer = new Container("Container1", "Test Address", logisticCenterId, ContainerStatus.Ready);
        var assembledRobots = new List<Robot> { robot, robot };

        _orderRepository
            .Setup(x => x.GetOrderById(order.Id))
            .Returns(order);

        _containerRepository
            .Setup(x => x.GetAllContainers())
            .Returns(new List<Container> { availableContainer });

        _robotAssemblyService
            .Setup(x => x.GetAssembledRobots(robot, 2))
            .Returns(assembledRobots);

        _containerRepository
            .Setup(x => x.UpdateContainer(availableContainer.Id, It.IsAny<Container>()))
            .Returns(true);

        var result = _packagingService.PackageOrder(order.Id, logisticCenterId);

        Assert.That(result, Is.True);

        _containerRepository.Verify(
            x => x.UpdateContainer(availableContainer.Id, It.Is<Container>(c =>
                c.RobotIds.Count == 2 &&
                c.ContainerStatus == ContainerStatus.InTransit
            )),
            Times.Exactly(2)
        );
    }

    [Test]
    public void PackageOrder_OrderNotFound_ReturnsFalse()
    {
        var orderId = Guid.NewGuid();
        var logisticCenterId = Guid.NewGuid();

        _orderRepository
            .Setup(x => x.GetOrderById(orderId))
            .Returns((Order)null);

        var result = _packagingService.PackageOrder(orderId, logisticCenterId);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, $"Order with ID {orderId} not found."),
            Times.Once
        );
    }

    [Test]
    public void PackageOrder_NoAvailableContainer_CreatesNewContainer()
    {

        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);
        _robotRepository
            .Setup(x => x.AddRobot(robot))
            .Returns(true);

        var orderItem = new OrderItem { RobotId = robot.Id, Amount = 1 };
        List<OrderItem> orderItems = new List<OrderItem> { orderItem };
        var order = new Order("Test Address", SaleType.DistributorSale, PaymentType.Advance, orderItems);
        order.OrderItems.Add(orderItem);

        var logisticCenter = new LogisticCenter("Test Address", "Zone A", 100);

        _logisticCenterRepository.Setup(x => x.GetLogisticCenterById(logisticCenter.Id))
            .Returns(logisticCenter);
        _logisticCenterRepository
        .Setup(x => x.AddContainerToLogisticCenter(logisticCenter.Id, It.IsAny<Guid>()))
        .Returns(true);

        var assembledRobots = new List<Robot> { robot };

        _orderRepository
            .Setup(x => x.GetOrderById(order.Id))
            .Returns(order);

        _containerRepository
            .Setup(x => x.GetAllContainers())
            .Returns(new List<Container>());

        _containerRepository
            .Setup(x => x.AddContainer(It.IsAny<Container>()))
            .Returns(true);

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
            .Setup(x => x.GetAllContainers())
            .Returns(new List<Container> { availableContainer });

        var result = _packagingService.PackageOrder(order.Id, logisticCenterId);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, $"There are no robots ordered in Order with ID {order.Id}."),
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

        _containerRepository.Verify(
            x => x.UpdateContainer(container.Id, It.Is<Container>(c =>
                c.ContainerStatus == ContainerStatus.InTransit
            )),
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
            x => x.Log(LogType.ERROR, $"Failed to update Container ID: {container.Id} in repository to InTransit status."),
            Times.Once
        );
    }

    [TearDown]
    public void TearDown()
    {
        _containerRepository = null;
        _orderRepository = null;
        _robotAssemblyService = null;
        _loggerService = null;
        _packagingService = null;
    }
}