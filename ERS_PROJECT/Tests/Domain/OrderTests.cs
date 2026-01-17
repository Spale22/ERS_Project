using Domain.Enumerations;
using Domain.Models;
using NUnit.Framework;

namespace Tests.Domain;

[TestFixture]
public class OrderTests
{
    [Test]
    [TestCase("Bulevar despota Stefana 5a, Novi Sad", SaleType.DirectSale, PaymentType.Leasing)]
    [TestCase("Ulica cara Dusana 4, Bratunac", SaleType.DirectSale, PaymentType.Cash)]
    [TestCase("Ulica Dzordza Vasingtona, Beograd", SaleType.DistributorSale, PaymentType.Advance)]
    public void Constructor_ValidParameters_CreatesOrderCorrectly(string address, SaleType saleType, PaymentType paymentType)
    {
        Order order = new(address, saleType, paymentType, new List<OrderItem>());

        Assert.That(order, Is.Not.Null);
        Assert.That(order.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(order.DestinationAddress, Is.EqualTo(address));
        Assert.That(order.SaleType, Is.EqualTo(saleType));
        Assert.That(order.PaymentType, Is.EqualTo(paymentType));
        Assert.That(order.OrderItems, Is.Not.Null);
        Assert.That(order.OrderItems.Count, Is.EqualTo(0));
        Assert.That(order.TotalValue, Is.EqualTo(0));
    }

    [Test]
    public void DefaultConstructor_CreatesOrderWithDefaultValues()
    {
        Order order = new();

        Assert.That(order, Is.Not.Null);
        Assert.That(order.Id, Is.EqualTo(Guid.Empty));
        Assert.That(order.DestinationAddress, Is.EqualTo(string.Empty));
        Assert.That(order.SaleType, Is.EqualTo(SaleType.Unknown));
        Assert.That(order.PaymentType, Is.EqualTo(PaymentType.Unknown));
        Assert.That(order.OrderItems, Is.Not.Null);
        Assert.That(order.OrderItems.Count, Is.EqualTo(0));
    }

    [Test]
    public void Constructor_WithOrderItems_CreatesOrderCorrectly()
    {
        Robot robot1 = new("Robot1", 1000, RobotPurpose.Welding, RobotSize.Small, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        Robot robot2 = new("Robot2", 1500, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        OrderItem item1 = new() { RobotId = robot1.Id, Amount = 2 };
        OrderItem item2 = new() { RobotId = robot2.Id, Amount = 3 };

        List<OrderItem> orderItems = new() { item1, item2 };
        Order order = new("Test Address", SaleType.DirectSale, PaymentType.Cash, orderItems);

        Assert.That(order, Is.Not.Null);
        Assert.That(order.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(order.DestinationAddress, Is.EqualTo("Test Address"));
        Assert.That(order.SaleType, Is.EqualTo(SaleType.DirectSale));
        Assert.That(order.PaymentType, Is.EqualTo(PaymentType.Cash));
        Assert.That(order.OrderItems, Is.Not.Null);
        Assert.That(order.OrderItems.Count, Is.EqualTo(2));
        Assert.That(order.OrderItems[0], Is.EqualTo(item1));
        Assert.That(order.OrderItems[1], Is.EqualTo(item2));
    }

    [Test]
    public void Constructor_GeneratesUniqueIds()
    {
        Order order1 = new("Address1", SaleType.DirectSale, PaymentType.Cash, new List<OrderItem>());
        Order order2 = new("Address2", SaleType.DistributorSale, PaymentType.Leasing, new List<OrderItem>());

        Assert.That(order1.Id, Is.Not.EqualTo(order2.Id));
    }
}