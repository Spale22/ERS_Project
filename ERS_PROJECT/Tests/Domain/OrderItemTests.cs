using Domain.Enumerations;
using Domain.Models;
using NUnit.Framework;

namespace Tests.Domain;

[TestFixture]
public class OrderItemTests
{
    [Test]
    [TestCase(1)]
    [TestCase(5)]
    [TestCase(10)]
    public void Constructor_ValidParameters_CreatesOrderItemCorrectly(int amount)
    {
        Robot robot = new("Industrial Robot", 15000, RobotPurpose.Welding, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        OrderItem orderItem = new(robot.Id, amount);

        Assert.That(orderItem, Is.Not.Null);
        Assert.That(orderItem.RobotId, Is.EqualTo(robot.Id));
        Assert.That(orderItem.Amount, Is.EqualTo(amount));
    }

    [Test]
    public void DefaultConstructor_CreatesOrderItemWithDefaultValues()
    {
        OrderItem orderItem = new();

        Assert.That(orderItem, Is.Not.Null);
        Assert.That(orderItem.RobotId, Is.Not.Null);
        Assert.That(orderItem.RobotId, Is.EqualTo(Guid.Empty));
        Assert.That(orderItem.Amount, Is.EqualTo(0));
    }

    [Test]
    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(-5)]
    public void Constructor_ZeroOrNegativeAmount_CreatesOrderItemWithSpecifiedAmount(int amount)
    {
        Robot robot = new("Service Robot", 8000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        OrderItem orderItem = new(robot.Id, amount);

        Assert.That(orderItem.Amount, Is.EqualTo(amount));
        Assert.That(orderItem.RobotId, Is.EqualTo(robot.Id));
    }

    [Test]
    public void Properties_CanBeModifiedAfterCreation()
    {
        Robot originalRobot = new("Original Robot", 1000, RobotPurpose.Assembly, RobotSize.Small, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        Robot newRobot = new("New Robot", 2000, RobotPurpose.Transport, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        OrderItem orderItem = new(originalRobot.Id, 3);

        orderItem.RobotId = newRobot.Id;
        orderItem.Amount = 7;

        Assert.That(orderItem.RobotId, Is.EqualTo(newRobot.Id));
        Assert.That(orderItem.Amount, Is.EqualTo(7));
    }
}