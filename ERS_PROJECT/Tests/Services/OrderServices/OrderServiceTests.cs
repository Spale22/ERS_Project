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

    [SetUp]
    public void Setup()
    {
        _orderRepository = new Mock<IOrderRepository>();
        _loggerService = new Mock<ILoggerService>();
        _robotRepository = new Mock<IRobotRepository>();
        _logisticCenterRepository = new Mock<ILogisticCenterRepository>();
        _packagingService = new Mock<IPackagingService>();
        _orderService = new OrderService(_orderRepository.Object, _robotRepository.Object, _logisticCenterRepository.Object, _loggerService.Object, _packagingService.Object, _logisticsService.Object);
    }

    [Test]
    [TestCase(PaymentType.Cash, SaleType.DirectSale)]
    [TestCase(PaymentType.Advance, SaleType.DistributorSale)]
    [TestCase(PaymentType.Leasing, SaleType.DistributorSale)]
    public void CreateOrder_ValidParameters_ReturnsTrue(PaymentType paymentType, SaleType saleType)
    {
        string destinationAddress = "123 Main Street, New York";
        var logisticCenter = new LogisticCenter("123 Main Street, New York", "123 Main Street, New York", 5000);

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        _orderRepository
            .Setup(x => x.AddOrder(It.IsAny<Order>()))
            .Returns(true);

        _packagingService
        .Setup(x => x.PackageOrder(It.IsAny<Guid>(), logisticCenter.Id))
        .Returns(true);

        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);

        _robotRepository
            .Setup(x => x.AddRobot(robot))
            .Returns(true);
        var orderItems = new List<OrderItem>() { new OrderItem(robot.Id, 1) };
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

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "Order created successfully"),
            Times.Once
        );
    }

    [Test]
    public void CreateOrder_InvalidPaymentType_ReturnsFalse()
    {
        PaymentType invalidPaymentType = (PaymentType)999;
        SaleType validSaleType = SaleType.DirectSale;

        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var orderItems = new List<OrderItem>() { new OrderItem(robot.Id, 1) };
        var result = _orderService.CreateOrder("Test address", invalidPaymentType, validSaleType, orderItems);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.WARNING, "Selected payment or sale type is invalid"),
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
        var orderItems = new List<OrderItem>() { new OrderItem(robot.Id, 1) };
        var result = _orderService.CreateOrder("Test address", validPaymentType, invalidSaleType, orderItems);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.WARNING, "Selected payment or sale type is invalid"),
            Times.Once
        );
    }

    [TearDown]
    public void TearDown()
    {
        _orderRepository = null;
        _loggerService = null;
        _orderService = null;
    }
}