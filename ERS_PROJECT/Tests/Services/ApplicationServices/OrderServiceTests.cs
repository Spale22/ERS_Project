using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.ApplicationServices;

namespace Tests.Services.ApplicationServices;

[TestFixture]
public class OrderServiceTests
{
    private Mock<IOrderRepository> _orderRepository;
    private Mock<ILoggerService> _loggerService;
    private Mock<IRobotRepository> _robotRepository;
    private OrderService _orderService;

    [SetUp]
    public void Setup()
    {
        _orderRepository = new Mock<IOrderRepository>();
        _loggerService = new Mock<ILoggerService>();
        _robotRepository = new Mock<IRobotRepository>();
        _orderService = new OrderService(_orderRepository.Object, _loggerService.Object, _robotRepository.Object);
    }

    [Test]
    [TestCase(PaymentType.Cash, SaleType.DirectSale)]
    [TestCase(PaymentType.Advance, SaleType.DistributorSale)]
    [TestCase(PaymentType.Leasing, SaleType.DistributorSale)]
    public void CreateOrder_ValidParameters_ReturnsTrue(PaymentType paymentType, SaleType saleType)
    {
        string destinationAddress = "123 Main Street, New York";

        _orderRepository
            .Setup(x => x.AddOrder(It.IsAny<Order>()))
            .Returns(true);
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        _robotRepository
            .Setup(x => x.GetRobotById(robot.Id))
            .Returns(robot);
        _robotRepository
            .Setup(x => x.AddRobot(robot))
            .Returns(true);
        var orderItems = new List<OrderItem>() { new OrderItem(robot.Id, 1)};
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