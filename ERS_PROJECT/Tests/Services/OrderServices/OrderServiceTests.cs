using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.OrderServices;

namespace Tests.Services.OrderServices;

[TestFixture]
public class OrderServiceTests
{
    private Mock<IOrderRepository> _orderRepository;
    private Mock<ILogisticCenterRepository> _logisticCenterRepository;
    private Mock<IRobotRepository> _robotRepository;
    private Mock<ILoggerService> _loggerService;
    private Mock<IPackagingService> _packagingService;
    private Mock<ILogisticsService> _logisticsService;
    private OrderService _orderService;

    public OrderServiceTests()
    {
        _orderRepository = new Mock<IOrderRepository>();
        _logisticCenterRepository = new Mock<ILogisticCenterRepository>();
        _robotRepository = new Mock<IRobotRepository>();
        _loggerService = new Mock<ILoggerService>();
        _packagingService = new Mock<IPackagingService>();
        _logisticsService = new Mock<ILogisticsService>();
        _orderService = new OrderService(_orderRepository.Object, _robotRepository.Object, _logisticCenterRepository.Object, _loggerService.Object, _packagingService.Object, _logisticsService.Object);
    }

    [SetUp]
    public void Setup()
    {
        _orderRepository = new Mock<IOrderRepository>();
        _logisticCenterRepository = new Mock<ILogisticCenterRepository>();
        _robotRepository = new Mock<IRobotRepository>();
        _loggerService = new Mock<ILoggerService>();
        _packagingService = new Mock<IPackagingService>();
        _logisticsService = new Mock<ILogisticsService>();
        _orderService = new OrderService(_orderRepository.Object, _robotRepository.Object, _logisticCenterRepository.Object, _loggerService.Object, _packagingService.Object, _logisticsService.Object);
    }

    [Test]
    [TestCase(PaymentType.Cash, SaleType.DirectSale)]
    [TestCase(PaymentType.Advance, SaleType.DistributorSale)]
    [TestCase(PaymentType.Leasing, SaleType.DistributorSale)]
    public void CreateOrder_ValidParameters_ReturnsTrue(PaymentType paymentType, SaleType saleType)
    {
        string destinationAddress = "123 Main Street, New York";
        var logisticCenter = new LogisticCenter("Test Center", "123 Main Street, New York", 5000);
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItems = new List<OrderItem> { new OrderItem(robot.Id, 1) };

        _logisticCenterRepository
            .Setup(x => x.GetLogisticCenterByName(destinationAddress))
            .Returns(logisticCenter);

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        _orderRepository
            .Setup(x => x.AddOrder(It.IsAny<Order>()))
            .Returns(true);

        _packagingService
            .Setup(x => x.PackageOrder(It.IsAny<Guid>(), logisticCenter.Id))
            .Returns(true);

        _logisticsService
            .Setup(x => x.DeliverContainers(1))
            .Returns(true);

        var result = _orderService.CreateOrder(destinationAddress, paymentType, saleType, orderItems);

        Assert.That(result, Is.True);

        _orderRepository.Verify(
            x => x.AddOrder(It.Is<Order>(o =>
                o.DestinationAddress == destinationAddress &&
                o.PaymentType == paymentType &&
                o.SaleType == saleType &&
                o.Id != Guid.Empty
            )),
            Times.Once
        );

        _packagingService.Verify(
            x => x.PackageOrder(It.IsAny<Guid>(), logisticCenter.Id),
            Times.Once
        );

        _logisticsService.Verify(
            x => x.DeliverContainers(1),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "[OrderService] Order created successfully."),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "[OrderService] Order packaged and shipped successfully."),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "[OrderService] Container delivered successfully."),
            Times.Once
        );
    }

    [Test]
    public void CreateOrder_InvalidPaymentType_ReturnsFalse()
    {
        PaymentType invalidPaymentType = (PaymentType)999;
        SaleType validSaleType = SaleType.DirectSale;
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItems = new List<OrderItem> { new OrderItem(robot.Id, 1) };

        var result = _orderService.CreateOrder("Test address", invalidPaymentType, validSaleType, orderItems);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.WARNING, "[OrderService] Selected payment or sale type is invalid"),
            Times.Once
        );

        _orderRepository.Verify(
            x => x.AddOrder(It.IsAny<Order>()),
            Times.Never
        );
    }

    [Test]
    public void CreateOrder_InvalidSaleType_ReturnsFalse()
    {
        PaymentType validPaymentType = PaymentType.Cash;
        SaleType invalidSaleType = (SaleType)999;
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItems = new List<OrderItem> { new OrderItem(robot.Id, 1) };

        var result = _orderService.CreateOrder("Test address", validPaymentType, invalidSaleType, orderItems);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.WARNING, "[OrderService] Selected payment or sale type is invalid"),
            Times.Once
        );

        _orderRepository.Verify(
            x => x.AddOrder(It.IsAny<Order>()),
            Times.Never
        );
    }

    [Test]
    public void CreateOrder_RobotNotFound_ReturnsFalse()
    {
        string destinationAddress = "123 Main Street";
        var nonExistentRobotId = Guid.NewGuid();
        var orderItems = new List<OrderItem> { new OrderItem(nonExistentRobotId, 1) };
        var emptyRobot = new Robot();

        _robotRepository
            .Setup(x => x.GetRobotById(nonExistentRobotId))
            .Returns(emptyRobot);

        var result = _orderService.CreateOrder(destinationAddress, PaymentType.Cash, SaleType.DirectSale, orderItems);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[OrderService] Ordered robot not found"),
            Times.Once
        );
    }

    [Test]
    public void CreateOrder_OrderRepositoryFails_ReturnsFalse()
    {
        string destinationAddress = "123 Main Street";
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItems = new List<OrderItem> { new OrderItem(robot.Id, 1) };

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        _orderRepository
            .Setup(x => x.AddOrder(It.IsAny<Order>()))
            .Returns(false);

        var result = _orderService.CreateOrder(destinationAddress, PaymentType.Cash, SaleType.DirectSale, orderItems);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[OrderService] Failed to add new Order to repository."),
            Times.Once
        );
    }

    [Test]
    public void CreateOrder_LogisticCenterNotFound_ReturnsFalse()
    {
        string destinationAddress = "Nonexistent Address";
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItems = new List<OrderItem> { new OrderItem(robot.Id, 1) };
        var emptyLogisticCenter = new LogisticCenter();

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        _orderRepository
            .Setup(x => x.AddOrder(It.IsAny<Order>()))
            .Returns(true);

        _logisticCenterRepository
            .Setup(x => x.GetLogisticCenterByName(destinationAddress))
            .Returns(emptyLogisticCenter);

        var result = _orderService.CreateOrder(destinationAddress, PaymentType.Cash, SaleType.DirectSale, orderItems);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[OrderService] No logistic center found for the given destination address."),
            Times.Once
        );
    }

    [Test]
    public void CreateOrder_PackagingFails_ReturnsFalse()
    {
        string destinationAddress = "123 Main Street";
        var logisticCenter = new LogisticCenter("Test Center", destinationAddress, 5000);
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItems = new List<OrderItem> { new OrderItem(robot.Id, 1) };

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        _orderRepository
            .Setup(x => x.AddOrder(It.IsAny<Order>()))
            .Returns(true);

        _logisticCenterRepository
            .Setup(x => x.GetLogisticCenterByName(destinationAddress))
            .Returns(logisticCenter);

        _packagingService
            .Setup(x => x.PackageOrder(It.IsAny<Guid>(), logisticCenter.Id))
            .Returns(false);

        var result = _orderService.CreateOrder(destinationAddress, PaymentType.Cash, SaleType.DirectSale, orderItems);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[OrderService] Failed to package the order."),
            Times.Once
        );
    }

    [Test]
    public void CreateOrder_DeliveryFails_ReturnsFalse()
    {
        string destinationAddress = "123 Main Street";
        var logisticCenter = new LogisticCenter("Test Center", destinationAddress, 5000);
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItems = new List<OrderItem> { new OrderItem(robot.Id, 1) };

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        _orderRepository
            .Setup(x => x.AddOrder(It.IsAny<Order>()))
            .Returns(true);

        _logisticCenterRepository
            .Setup(x => x.GetLogisticCenterByName(destinationAddress))
            .Returns(logisticCenter);

        _packagingService
            .Setup(x => x.PackageOrder(It.IsAny<Guid>(), logisticCenter.Id))
            .Returns(true);

        _logisticsService
            .Setup(x => x.DeliverContainers(1))
            .Returns(false);

        var result = _orderService.CreateOrder(destinationAddress, PaymentType.Cash, SaleType.DirectSale, orderItems);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[OrderService] Failed to deliver container."),
            Times.Once
        );
    }

    [Test]
    public void GetOrderedRobotModelName_ValidRobotId_ReturnsModelName()
    {
        var robot = new Robot("TestModel", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        var result = _orderService.GetOrderedRobotModelName(robot.Id);

        Assert.That(result, Is.EqualTo("TestModel"));
    }

    [Test]
    public void GetOrderedRobotModelName_InvalidRobotId_ReturnsEmptyString()
    {
        var invalidRobotId = Guid.NewGuid();
        var emptyRobot = new Robot();

        _robotRepository
            .Setup(x => x.GetRobotById(invalidRobotId))
            .Returns(emptyRobot);

        var result = _orderService.GetOrderedRobotModelName(invalidRobotId);

        Assert.That(result, Is.EqualTo(string.Empty));

        _loggerService.Verify(
            x => x.Log(LogType.WARNING, "[OrderService] Robot not found for the given ID."),
            Times.Once
        );
    }
}