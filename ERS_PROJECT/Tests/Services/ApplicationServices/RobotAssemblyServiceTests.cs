using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.ApplicationServices;

namespace Tests.Services.ApplicationServices;

[TestFixture]
public class RobotAssemblyServiceTests
{
    private Mock<IRobotRepository> _robotRepository;
    private Mock<IComponentRepository> _componentRepository;
    private Mock<IComponentProductionService> _componentProductionService;
    private Mock<ILoggerService> _loggerService;
    private RobotAssemblyService _robotAssemblyService;

    [SetUp]
    public void Setup()
    {
        _robotRepository = new Mock<IRobotRepository>();
        _componentRepository = new Mock<IComponentRepository>();
        _componentProductionService = new Mock<IComponentProductionService>();
        _loggerService = new Mock<ILoggerService>();
        _robotAssemblyService = new RobotAssemblyService(_componentRepository.Object, _robotRepository.Object, _componentProductionService.Object, _loggerService.Object);
    }

    [Test]
    public void StartAssembly_ValidRobotWithAvailableComponents_ReturnsAssembledRobot()
    {
        var keyComponentId = Guid.NewGuid();
        var secondaryComponentId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Assembly, RobotSize.Large, keyComponentId, secondaryComponentId, DateTime.Now);

        var keyComponent = new Component("Key Component", 0.01, "Steel", "Germany", ComponentStatus.Tested);
        var secondaryComponent = new Component("Secondary Component", 0.012, "Aluminum", "Japan", ComponentStatus.Tested);

        var availableKeyComponent = new Component("Key Component", 0.011, "Steel", "Germany", ComponentStatus.Tested);
        var availableSecondaryComponent = new Component("Secondary Component", 0.009, "Aluminum", "Japan", ComponentStatus.Tested);

        _componentRepository.Setup(x => x.GetComponentById(keyComponentId)).Returns(keyComponent);
        _componentRepository.Setup(x => x.GetComponentById(secondaryComponentId)).Returns(secondaryComponent);
        _componentRepository.Setup(x => x.GetComponentsByName(keyComponent.Name)).Returns(new[] { keyComponent, availableKeyComponent });
        _componentRepository.Setup(x => x.GetComponentsByName(secondaryComponent.Name)).Returns(new[] { secondaryComponent, availableSecondaryComponent });
        _componentRepository.Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>())).Returns(true);
        _robotRepository.Setup(x => x.AddRobot(It.IsAny<Robot>())).Returns(true);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(result.Model, Is.EqualTo(robot.Model));
        Assert.That(result.Price, Is.EqualTo(robot.Price));
        Assert.That(result.Purpose, Is.EqualTo(robot.Purpose));

        _componentRepository.Verify(x => x.UpdateComponent(It.IsAny<Guid>(), It.Is<Component>(c => c.CStatus == ComponentStatus.Installed)), Times.Exactly(2));
        _robotRepository.Verify(x => x.AddRobot(It.IsAny<Robot>()), Times.Once);
    }

    [Test]
    public void StartAssembly_KeyComponentNotFound_ReturnsEmptyRobot()
    {
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Welding, RobotSize.Small, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        _componentRepository.Setup(x => x.GetComponentById(robot.KeyComponentId)).Returns((Component)null);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result.Id, Is.EqualTo(Guid.Empty));

        _loggerService.Verify(x => x.Log(LogType.ERROR, "Key component undefined"), Times.Once);
    }

    [Test]
    public void StartAssembly_SecondaryComponentNotFound_ReturnsEmptyRobot()
    {
        var keyComponent = new Component("Key Component", 0.01, "Steel", "Germany", ComponentStatus.Tested);
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Transport, RobotSize.Small, keyComponent.Id, Guid.NewGuid(), DateTime.Now);

        _componentRepository.Setup(x => x.GetComponentById(robot.KeyComponentId)).Returns(keyComponent);
        _componentRepository.Setup(x => x.GetComponentById(robot.SecondaryComponentId)).Returns((Component)null);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result.Id, Is.EqualTo(Guid.Empty));

        _loggerService.Verify(x => x.Log(LogType.ERROR, "Secondary component undefined"), Times.Once);
    }

    [Test]
    public void StartAssembly_NoAvailableComponents_ManufacturesNewComponents()
    {
        var keyComponentId = Guid.NewGuid();
        var secondaryComponentId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Assembly, RobotSize.Small, keyComponentId, secondaryComponentId, DateTime.Now);

        var keyComponent = new Component("Key Component", 0.01, "Steel", "Germany", ComponentStatus.Installed);
        var secondaryComponent = new Component("Secondary Component", 0.012, "Aluminum", "Japan", ComponentStatus.Installed);
        var newKeyComponent = new Component("Key Component", 0.011, "Steel", "Germany", ComponentStatus.Produced);
        var newSecondaryComponent = new Component("Secondary Component", 0.009, "Aluminum", "Japan", ComponentStatus.Produced);

        _componentRepository.Setup(x => x.GetComponentById(keyComponentId)).Returns(keyComponent);
        _componentRepository.Setup(x => x.GetComponentById(secondaryComponentId)).Returns(secondaryComponent);
        _componentRepository.Setup(x => x.GetComponentsByName(keyComponent.Name)).Returns(new[] { keyComponent });
        _componentRepository.Setup(x => x.GetComponentsByName(secondaryComponent.Name)).Returns(new[] { secondaryComponent });
        _componentProductionService.Setup(x => x.ManufactureComponent(keyComponent.Name, keyComponent.ManufactureMaterial, keyComponent.ManufactureMaterial)).Returns(newKeyComponent);
        _componentProductionService.Setup(x => x.ManufactureComponent(secondaryComponent.Name, secondaryComponent.ManufactureMaterial, secondaryComponent.ManufactureMaterial)).Returns(newSecondaryComponent);
        _componentProductionService.Setup(x => x.CalibratePrecision(It.IsAny<Component>())).Returns(true);
        _componentRepository.Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>())).Returns(true);
        _robotRepository.Setup(x => x.AddRobot(It.IsAny<Robot>())).Returns(true);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result.Id, Is.Not.EqualTo(Guid.Empty));

        _componentProductionService.Verify(x => x.ManufactureComponent(keyComponent.Name, keyComponent.ManufactureMaterial, keyComponent.ManufactureMaterial), Times.Once);
        _componentProductionService.Verify(x => x.ManufactureComponent(secondaryComponent.Name, secondaryComponent.ManufactureMaterial, secondaryComponent.ManufactureMaterial), Times.Once);
        _componentProductionService.Verify(x => x.CalibratePrecision(newKeyComponent), Times.Once);
        _componentProductionService.Verify(x => x.CalibratePrecision(newSecondaryComponent), Times.Once);
    }

    [Test]
    public void GetAssembledRobots_ValidRequest_ReturnsRequestedNumberOfRobots()
    {
        var componentsStore = new List<Component>();
        var keyComponent = new Component("Key Component", 0.01, "Steel", "Germany", ComponentStatus.Tested);
        var secondaryComponent = new Component("Secondary Component", 0.012, "Aluminum", "Japan", ComponentStatus.Tested);
        componentsStore.Add(keyComponent);
        componentsStore.Add(secondaryComponent);

        var robot = new Robot("TestRobot", 10000, RobotPurpose.Welding, RobotSize.Large, keyComponent.Id, secondaryComponent.Id, DateTime.Now);
        int numberOfUnits = 3;

        _robotRepository.Setup(x => x.AddRobot(It.IsAny<Robot>())).Returns(true);
        _componentRepository.Setup(x => x.GetComponentById(robot.KeyComponentId)).Returns(keyComponent);
        _componentRepository.Setup(x => x.GetComponentById(robot.SecondaryComponentId)).Returns(secondaryComponent);
        _componentRepository.Setup(x => x.GetComponentsByName(It.IsAny<string>()))
            .Returns((string name) => componentsStore.Where(c => c.Name == name).ToList());
        _componentRepository.Setup(x => x.AddComponent(It.IsAny<Component>()))
            .Returns((Component c) =>
            {
                componentsStore.Add(c);
                return true;
            });
        _componentRepository.Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>()))
            .Returns((Guid id, Component updated) =>
            {
                var idx = componentsStore.FindIndex(c => c.Id == id);
                if (idx >= 0)
                {
                    componentsStore[idx] = updated;
                    return true;
                }
                return false;
            });

        var realComponentProductionService = new ComponentProductionService(_componentRepository.Object, _loggerService.Object);
        _robotAssemblyService = new RobotAssemblyService(_componentRepository.Object, _robotRepository.Object, realComponentProductionService, _loggerService.Object);

        var result = _robotAssemblyService.GetAssembledRobots(robot, numberOfUnits);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(numberOfUnits));
        Assert.That(result.All(r => r.Id != Guid.Empty), Is.True);

        _loggerService.Verify(x => x.Log(LogType.INFO, "Robot assembly was successful."), Times.Once);
    }

    [Test]
    public void GetAssembledRobots_AssemblyFails_ReturnsEmptyList()
    {
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Transport, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);

        _componentRepository.Setup(x => x.GetComponentById(It.IsAny<Guid>())).Returns((Component)null);

        var result = _robotAssemblyService.GetAssembledRobots(robot, 2);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(0));

        _loggerService.Verify(x => x.Log(LogType.ERROR, "Robot assembly failed."), Times.Once);
    }

    [TearDown]
    public void TearDown()
    {
        _robotRepository = null;
        _componentRepository = null;
        _componentProductionService = null;
        _loggerService = null;
        _robotAssemblyService = null;
    }
}