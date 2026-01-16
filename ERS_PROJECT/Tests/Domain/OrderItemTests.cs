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

        OrderItem orderItem = new(robot, amount);

        Assert.That(orderItem, Is.Not.Null);
        Assert.That(orderItem.Robot, Is.EqualTo(robot));
        Assert.That(orderItem.Amount, Is.EqualTo(amount));
    }

    [Test]
    public void DefaultConstructor_CreatesOrderItemWithDefaultValues()
    {
        OrderItem orderItem = new();

        Assert.That(orderItem, Is.Not.Null);
        Assert.That(orderItem.Robot, Is.Not.Null);
        Assert.That(orderItem.Robot.Id, Is.EqualTo(Guid.Empty));
        Assert.That(orderItem.Amount, Is.EqualTo(0));
    }

    [Test]
    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(-5)]
    public void Constructor_ZeroOrNegativeAmount_CreatesOrderItemWithSpecifiedAmount(int amount)
    {
        Robot robot = new("Service Robot", 8000, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        OrderItem orderItem = new(robot, amount);

        Assert.That(orderItem.Amount, Is.EqualTo(amount));
        Assert.That(orderItem.Robot, Is.EqualTo(robot));
    }

    [Test]
    public void Constructor_NullRobot_CreatesOrderItemWithNullRobot()
    {
        OrderItem orderItem = new(null, 5);

        Assert.That(orderItem.Robot, Is.Null);
        Assert.That(orderItem.Amount, Is.EqualTo(5));
    }

    [Test]
    public void Properties_CanBeModifiedAfterCreation()
    {
        Robot originalRobot = new("Original Robot", 1000, RobotPurpose.Assembly, RobotSize.Small, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        Robot newRobot = new("New Robot", 2000, RobotPurpose.Transport, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        OrderItem orderItem = new(originalRobot, 3);

        orderItem.Robot = newRobot;
        orderItem.Amount = 7;

        Assert.That(orderItem.Robot, Is.EqualTo(newRobot));
        Assert.That(orderItem.Amount, Is.EqualTo(7));
    }
}