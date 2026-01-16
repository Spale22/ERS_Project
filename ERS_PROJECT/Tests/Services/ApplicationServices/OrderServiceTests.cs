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
    private OrderService _orderService;

    [SetUp]
    public void Setup()
    {
        _orderRepository = new Mock<IOrderRepository>();
        _loggerService = new Mock<ILoggerService>();
        _orderService = new OrderService(_orderRepository.Object, _loggerService.Object);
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

        var result = _orderService.CreateOrder(destinationAddress, paymentType, saleType);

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

        var result = _orderService.CreateOrder("Test Address", invalidPaymentType, validSaleType);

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

        var result = _orderService.CreateOrder("Test Address", validPaymentType, invalidSaleType);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.WARNING, "Selected payment or sale type is invalid"),
            Times.Once
        );
    }

    [Test]
    public void AddOrderItem_ValidOrderAndNewRobot_ReturnsTrue()
    {
        var orderId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var order = new Order("Test Address", SaleType.DirectSale, PaymentType.Cash);
        int amount = 5;

        _orderRepository
            .Setup(x => x.GetOrderById(orderId))
            .Returns(order);

        _orderRepository
            .Setup(x => x.AddOrderItemToOrder(orderId, It.IsAny<OrderItem>()))
            .Returns(true);

        // Act
        var result = _orderService.AddOrderItem(orderId, robot, amount);

        // Assert
        Assert.That(result, Is.True);

        _orderRepository.Verify(
            x => x.AddOrderItemToOrder(orderId, It.Is<OrderItem>(item =>
                item.Robot.Id == robot.Id &&
                item.Amount == amount
            )),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "Order item successfully added to selected order"),
            Times.Once
        );
    }

    [Test]
    public void AddOrderItem_ExistingRobotInOrder_UpdatesAmountAndReturnsTrue()
    {
        var orderId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var order = new Order("Test Address", SaleType.DistributorSale, PaymentType.Advance);
        
        var existingItem = new OrderItem { Robot = robot, Amount = 3 };
        order.OrderItems.Add(existingItem);
        
        int additionalAmount = 2;

        _orderRepository
            .Setup(x => x.GetOrderById(orderId))
            .Returns(order);

        var result = _orderService.AddOrderItem(orderId, robot, additionalAmount);

        Assert.That(result, Is.True);
        Assert.That(existingItem.Amount, Is.EqualTo(5)); 

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "Order item updated successfully"),
            Times.Once
        );

        _orderRepository.Verify(
            x => x.AddOrderItemToOrder(It.IsAny<Guid>(), It.IsAny<OrderItem>()),
            Times.Never
        );
    }

    [Test]
    public void AddOrderItem_OrderNotFound_ReturnsFalse()
    {
        var orderId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        _orderRepository
            .Setup(x => x.GetOrderById(orderId))
            .Returns((Order)null);

        var result = _orderService.AddOrderItem(orderId, robot, 1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "Selected order doesn't exist"),
            Times.Once
        );
    }

    [Test]
    public void AddOrderItem_OrderWithEmptyId_ReturnsFalse()
    {
        var orderId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 1000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var order = new Order();

        _orderRepository
            .Setup(x => x.GetOrderById(orderId))
            .Returns(order);

        var result = _orderService.AddOrderItem(orderId, robot, 1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "Selected order doesn't exist"),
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