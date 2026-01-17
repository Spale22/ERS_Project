using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.ProductionServices;

namespace Tests.Services.ProductionServices;

[TestFixture]
public class RobotAssemblyServiceTests
{
    private Mock<IRobotRepository> _robotRepository;
    private Mock<IComponentRepository> _componentRepository;
    private Mock<IComponentProductionService> _componentProductionService;
    private Mock<ILoggerService> _loggerService;
    private RobotAssemblyService _robotAssemblyService;

    public RobotAssemblyServiceTests()
    {
        _robotRepository = new Mock<IRobotRepository>();
        _componentRepository = new Mock<IComponentRepository>();
        _componentProductionService = new Mock<IComponentProductionService>();
        _loggerService = new Mock<ILoggerService>();
        _robotAssemblyService = new RobotAssemblyService(_componentRepository.Object, _robotRepository.Object, _componentProductionService.Object, _loggerService.Object);
    }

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
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(keyComponent.Name, ComponentStatus.Tested)).Returns(availableKeyComponent);
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(secondaryComponent.Name, ComponentStatus.Tested)).Returns(availableSecondaryComponent);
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

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "[RobotAssemblyService] Robot assembly was successful"),
            Times.Once
        );
    }

    [Test]
    public void StartAssembly_KeyComponentNotFound_ReturnsEmptyRobot()
    {
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Welding, RobotSize.Small, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var emptyComponent = new Component();

        _componentRepository.Setup(x => x.GetComponentById(robot.KeyComponentId)).Returns(emptyComponent);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result.Id, Is.EqualTo(Guid.Empty));

        _loggerService.Verify(x => x.Log(LogType.ERROR, "[RobotAssemblyService] Key component undefined"), Times.Once);
    }

    [Test]
    public void StartAssembly_SecondaryComponentNotFound_ReturnsEmptyRobot()
    {
        var keyComponent = new Component("Key Component", 0.01, "Steel", "Germany", ComponentStatus.Tested);
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Transport, RobotSize.Small, keyComponent.Id, Guid.NewGuid(), DateTime.Now);
        var emptyComponent = new Component();

        _componentRepository.Setup(x => x.GetComponentById(robot.KeyComponentId)).Returns(keyComponent);
        _componentRepository.Setup(x => x.GetComponentById(robot.SecondaryComponentId)).Returns(emptyComponent);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result.Id, Is.EqualTo(Guid.Empty));

        _loggerService.Verify(x => x.Log(LogType.ERROR, "[RobotAssemblyService] Secondary component undefined"), Times.Once);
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
        var emptyComponent = new Component();

        _componentRepository.Setup(x => x.GetComponentById(keyComponentId)).Returns(keyComponent);
        _componentRepository.Setup(x => x.GetComponentById(secondaryComponentId)).Returns(secondaryComponent);
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(keyComponent.Name, ComponentStatus.Tested)).Returns(emptyComponent);
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(secondaryComponent.Name, ComponentStatus.Tested)).Returns(emptyComponent);
        _componentProductionService.Setup(x => x.ManufactureComponent(keyComponent.Name, keyComponent.ManufactureMaterial, keyComponent.ManufactureCountry)).Returns(newKeyComponent);
        _componentProductionService.Setup(x => x.ManufactureComponent(secondaryComponent.Name, secondaryComponent.ManufactureMaterial, secondaryComponent.ManufactureCountry)).Returns(newSecondaryComponent);
        _componentProductionService.Setup(x => x.CalibratePrecision(It.IsAny<Component>())).Returns(true);
        _componentRepository.Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>())).Returns(true);
        _robotRepository.Setup(x => x.AddRobot(It.IsAny<Robot>())).Returns(true);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result.Id, Is.Not.EqualTo(Guid.Empty));

        _componentProductionService.Verify(x => x.ManufactureComponent(keyComponent.Name, keyComponent.ManufactureMaterial, keyComponent.ManufactureCountry), Times.Once);
        _componentProductionService.Verify(x => x.ManufactureComponent(secondaryComponent.Name, secondaryComponent.ManufactureMaterial, secondaryComponent.ManufactureCountry), Times.Once);
        _componentProductionService.Verify(x => x.CalibratePrecision(newKeyComponent), Times.Once);
        _componentProductionService.Verify(x => x.CalibratePrecision(newSecondaryComponent), Times.Once);

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "[RobotAssemblyService] Robot assembly was successful"),
            Times.Once
        );
    }

    [Test]
    public void StartAssembly_ComponentManufacturingFails_ReturnsEmptyRobot()
    {
        var keyComponentId = Guid.NewGuid();
        var secondaryComponentId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Assembly, RobotSize.Small, keyComponentId, secondaryComponentId, DateTime.Now);

        var keyComponent = new Component("Key Component", 0.01, "Steel", "Germany", ComponentStatus.Installed);
        var secondaryComponent = new Component("Secondary Component", 0.012, "Aluminum", "Japan", ComponentStatus.Installed);
        var emptyComponent = new Component();

        _componentRepository.Setup(x => x.GetComponentById(keyComponentId)).Returns(keyComponent);
        _componentRepository.Setup(x => x.GetComponentById(secondaryComponentId)).Returns(secondaryComponent);
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(keyComponent.Name, ComponentStatus.Tested)).Returns(emptyComponent);
        _componentProductionService.Setup(x => x.ManufactureComponent(keyComponent.Name, keyComponent.ManufactureMaterial, keyComponent.ManufactureCountry)).Returns(emptyComponent);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result.Id, Is.EqualTo(Guid.Empty));

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[RobotAssemblyService] Manufacturing needed components was unsuccessful"),
            Times.Once
        );
    }

    [Test]
    public void StartAssembly_ComponentUpdateFails_ReturnsEmptyRobot()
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
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(keyComponent.Name, ComponentStatus.Tested)).Returns(availableKeyComponent);
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(secondaryComponent.Name, ComponentStatus.Tested)).Returns(availableSecondaryComponent);
        _componentRepository.Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>())).Returns(false);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result.Id, Is.EqualTo(Guid.Empty));

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[RobotAssemblyService] Updating key component in repository was unsuccessful"),
            Times.Once
        );
    }

    [Test]
    public void StartAssembly_RobotRepositoryAddFails_ReturnsEmptyRobot()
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
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(keyComponent.Name, ComponentStatus.Tested)).Returns(availableKeyComponent);
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(secondaryComponent.Name, ComponentStatus.Tested)).Returns(availableSecondaryComponent);
        _componentRepository.Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>())).Returns(true);
        _robotRepository.Setup(x => x.AddRobot(It.IsAny<Robot>())).Returns(false);

        var result = _robotAssemblyService.StartAssembly(robot);

        Assert.That(result.Id, Is.EqualTo(Guid.Empty));

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[RobotAssemblyService] Adding robot to repository was unsuccessful"),
            Times.Once
        );
    }

    [Test]
    public void GetAssembledRobots_ValidRequest_ReturnsRequestedNumberOfRobots()
    {
        var keyComponentId = Guid.NewGuid();
        var secondaryComponentId = Guid.NewGuid();
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Welding, RobotSize.Large, keyComponentId, secondaryComponentId, DateTime.Now);
        int numberOfUnits = 3;

        var keyComponent = new Component("Key Component", 0.01, "Steel", "Germany", ComponentStatus.Tested);
        var secondaryComponent = new Component("Secondary Component", 0.012, "Aluminum", "Japan", ComponentStatus.Tested);
        var availableKeyComponent = new Component("Key Component", 0.011, "Steel", "Germany", ComponentStatus.Tested);
        var availableSecondaryComponent = new Component("Secondary Component", 0.009, "Aluminum", "Japan", ComponentStatus.Tested);

        _componentRepository.Setup(x => x.GetComponentById(keyComponentId)).Returns(keyComponent);
        _componentRepository.Setup(x => x.GetComponentById(secondaryComponentId)).Returns(secondaryComponent);
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(keyComponent.Name, ComponentStatus.Tested)).Returns(availableKeyComponent);
        _componentRepository.Setup(x => x.GetComponentsByNameAndStatus(secondaryComponent.Name, ComponentStatus.Tested)).Returns(availableSecondaryComponent);
        _componentRepository.Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>())).Returns(true);
        _robotRepository.Setup(x => x.AddRobot(It.IsAny<Robot>())).Returns(true);

        var result = _robotAssemblyService.GetAssembledRobots(robot, numberOfUnits);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(numberOfUnits));
        Assert.That(result.All(r => r.Id != Guid.Empty), Is.True);

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "[RobotAssemblyService] Robot assembly was successful."),
            Times.Once
        );
    }

    [Test]
    public void GetAssembledRobots_AssemblyFails_ReturnsEmptyList()
    {
        var robot = new Robot("TestRobot", 10000, RobotPurpose.Transport, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now);
        var emptyComponent = new Component();

        _componentRepository.Setup(x => x.GetComponentById(It.IsAny<Guid>())).Returns(emptyComponent);

        var result = _robotAssemblyService.GetAssembledRobots(robot, 2);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(0));

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[RobotAssemblyService] Robot assembly failed."),
            Times.Once
        );
    }
}