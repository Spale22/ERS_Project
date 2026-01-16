using Domain.Enumerations;
using Domain.Models;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class RobotTests
    {
        [Test]
        [TestCase("IndustrialBot-X1", 15000, RobotPurpose.Assembly, RobotSize.Large)]
        [TestCase("ServiceBot-A2", 8000, RobotPurpose.Transport, RobotSize.Small)]
        [TestCase("MilitaryBot-Z9", 25000, RobotPurpose.Welding, RobotSize.Small)]
        public void Constructor_ValidParameters_CreatesRobotCorrectly(string model, int price, RobotPurpose purpose, RobotSize payload)
        {
            Guid keyComponentId = Guid.NewGuid();
            Guid secondaryComponentId = Guid.NewGuid();
            DateTime assemblyDate = DateTime.Now;

            Robot robot = new(model, price, purpose, payload, keyComponentId, secondaryComponentId, assemblyDate);

            Assert.That(robot, Is.Not.Null);
            Assert.That(robot.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(robot.Model, Is.EqualTo(model));
            Assert.That(robot.Price, Is.EqualTo(price));
            Assert.That(robot.Purpose, Is.EqualTo(purpose));
            Assert.That(robot.Payload, Is.EqualTo(payload));
            Assert.That(robot.KeyComponentId, Is.EqualTo(keyComponentId));
            Assert.That(robot.SecondaryComponentId, Is.EqualTo(secondaryComponentId));
            Assert.That(robot.FinalAssemblyDate, Is.EqualTo(assemblyDate));
            Assert.That(robot.SerialNumber, Is.EqualTo($"RB-2025-{robot.Id}"));
        }

        [Test]
        public void DefaultConstructor_CreatesRobotWithDefaultValues()
        {
            Robot robot = new();

            Assert.That(robot, Is.Not.Null);
            Assert.That(robot.Id, Is.EqualTo(Guid.Empty));
            Assert.That(robot.Model, Is.EqualTo(string.Empty));
            Assert.That(robot.Price, Is.EqualTo(0));
            Assert.That(robot.Purpose, Is.EqualTo(RobotPurpose.Unknown));
            Assert.That(robot.Payload, Is.EqualTo(RobotSize.Unknown));
            Assert.That(robot.KeyComponentId, Is.EqualTo(Guid.Empty));
            Assert.That(robot.SecondaryComponentId, Is.EqualTo(Guid.Empty));
            Assert.That(robot.FinalAssemblyDate, Is.EqualTo(DateTime.MinValue));
            Assert.That(robot.SerialNumber, Is.EqualTo(string.Empty));
        }

        [Test]
        public void Constructor_GeneratesCorrectSerialNumber()
        {
            Guid keyComponent = Guid.NewGuid();
            Guid secondaryComponent = Guid.NewGuid();

            Robot robot = new("TestModel", 1000, RobotPurpose.Assembly, RobotSize.Large, keyComponent, secondaryComponent, DateTime.Now);

            Assert.That(robot.SerialNumber, Is.EqualTo($"RB-2025-{robot.Id}"));
        }
    }
}