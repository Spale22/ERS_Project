using Domain.Constants;
using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.ApplicationServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tests.Services.ApplicationServices;

[TestFixture]
public class ComponentProductionServiceTests
{
    private Mock<IComponentRepository> _componentRepository;
    private Mock<ILoggerService> _loggerService;
    private ComponentProductionService _componentProductionService;

    [SetUp]
    public void Setup()
    {
        _componentRepository = new Mock<IComponentRepository>();
        _loggerService = new Mock<ILoggerService>();
        _componentProductionService = new ComponentProductionService(_componentRepository.Object, _loggerService.Object);
    }

    [Test]
    [TestCase("Motor Controller", "Steel", "Germany")]
    [TestCase("Sensor Array", "Silicon", "Japan")]
    [TestCase("Power Supply", "Copper", "USA")]
    public void ManufactureComponent_ValidParameters_ReturnsNewComponent(string name, string material, string country)
    {
        _componentRepository
            .Setup(x => x.AddComponent(It.IsAny<Component>()))
            .Returns(true);

        var result = _componentProductionService.ManufactureComponent(name, material, country);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(result.Name, Is.EqualTo(name));
        Assert.That(result.ManufactureMaterial, Is.EqualTo(material));
        Assert.That(result.ManufactureCountry, Is.EqualTo(country));
        Assert.That(result.CStatus, Is.EqualTo(ComponentStatus.Produced));
        Assert.That(result.PrecisionLevel, Is.GreaterThan(0.001));
        Assert.That(result.PrecisionLevel, Is.LessThan(0.1));

        _componentRepository.Verify(
            x => x.AddComponent(It.Is<Component>(c =>
                c.Name == name &&
                c.ManufactureMaterial == material &&
                c.ManufactureCountry == country &&
                c.CStatus == ComponentStatus.Produced
            )),
            Times.Once
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, $"Manufacturing component <{name}> was successful"),
            Times.Once
        );
    }

    [Test]
    public void ManufactureComponent_RepositoryAddFails_ReturnsEmptyComponent()
    {
        string componentName = "Test Component";
        _componentRepository
            .Setup(x => x.AddComponent(It.IsAny<Component>()))
            .Returns(false);

        var result = _componentProductionService.ManufactureComponent(componentName, "Material", "Country");

        Assert.That(result.Id, Is.EqualTo(Guid.Empty));

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, $"Adding component <{componentName}> to repository was unsuccessful"),
            Times.Once
        );
    }

    [Test]
    public void CalibratePrecision_ComponentAboveTolerance_AdjustsPrecisionAndMarksTested()
    {
        var component = new Component("Test Component", 0.05, "Steel", "Germany", ComponentStatus.Produced);
        var producedComponents = new List<Component> { component };

        _componentRepository
            .Setup(x => x.GetComponentsByName(component.Name))
            .Returns(producedComponents);
        _componentRepository
            .Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>()))
            .Returns(true);

        var result = _componentProductionService.CalibratePrecision(component);

        Assert.That(result, Is.True);
        Assert.That(component.PrecisionLevel, Is.EqualTo(OptimalComponentTolerance.Tolerance));

        _loggerService.Verify(
        x => x.Log(LogType.INFO, $"Marking 1 components of type <{component.Name}> as tested was successful"),
            Times.Once
        );
    }

    [Test]
    public void CalibratePrecision_ComponentWithinTolerance_OnlyMarksTested()
    {
        var component = new Component("Test Component", 0.01, "Steel", "Germany", ComponentStatus.Produced);
        var producedComponents = new List<Component> { component };

        _componentRepository
            .Setup(x => x.GetComponentsByName(component.Name))
            .Returns(producedComponents);
        _componentRepository
            .Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>()))
            .Returns(true);

        double originalPrecision = component.PrecisionLevel;
        var result = _componentProductionService.CalibratePrecision(component);

        Assert.That(result, Is.True);
        Assert.That(component.PrecisionLevel, Is.EqualTo(originalPrecision));
    }

    [Test]
    [TestCase(1)]
    [TestCase(3)]
    [TestCase(5)]
    public void MarkComponentAsTested_ValidComponents_MarksRequestedNumber(int numberOfComponents)
    {
        string componentName = "Test Component";
        var components = new List<Component>();
        for (int i = 0; i < numberOfComponents + 2; i++)
            components.Add(new Component(componentName, 0.01, "Steel", "Germany", ComponentStatus.Produced));

        _componentRepository
            .Setup(x => x.GetComponentsByName(componentName))
            .Returns(components);
        _componentRepository
            .Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>()))
            .Returns(true);

        var result = _componentProductionService.MarkComponentAsTested(componentName, numberOfComponents);

        Assert.That(result, Is.True);

        var testedComponents = components.Where(c => c.CStatus == ComponentStatus.Tested).Count();

        Assert.That(testedComponents, Is.EqualTo(numberOfComponents));

        _componentRepository.Verify(
            x => x.UpdateComponent(It.IsAny<Guid>(), It.Is<Component>(c => c.CStatus == ComponentStatus.Tested)),
            Times.Exactly(numberOfComponents)
        );

        _loggerService.Verify(
            x => x.Log(LogType.INFO, $"Marking {numberOfComponents} components of type <{componentName}> as tested was successful"),
            Times.Once
        );
    }

    [Test]
    public void MarkComponentAsTested_NotEnoughComponents_ReturnsFalse()
    {
        string componentName = "Test Component";
        var components = new List<Component>
        {
            new Component(componentName, 0.01, "Steel", "Germany", ComponentStatus.Produced)
        };

        _componentRepository
            .Setup(x => x.GetComponentsByName(componentName))
            .Returns(components);
        _componentRepository
            .Setup(x => x.UpdateComponent(It.IsAny<Guid>(), It.IsAny<Component>()))
            .Returns(true);

        var result = _componentProductionService.MarkComponentAsTested(componentName, 3);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, $"Marking components of type <{componentName}> as tested was unsuccessful"),
            Times.Once
        );
    }

    [Test]
    public void MarkComponentAsTested_NoProducedComponents_ReturnsFalse()
    {
        string componentName = "Test Component";
        var components = new List<Component>
        {
            new Component(componentName, 0.01, "Steel", "Germany", ComponentStatus.Tested),
            new Component(componentName, 0.01, "Steel", "Germany", ComponentStatus.Installed)
        };

        _componentRepository
            .Setup(x => x.GetComponentsByName(componentName))
            .Returns(components);

        var result = _componentProductionService.MarkComponentAsTested(componentName, 1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, $"Marking components of type <{componentName}> as tested was unsuccessful"),
            Times.Once
        );
    }

    [TearDown]
    public void TearDown()
    {
        _componentRepository = null;
        _loggerService = null;
        _componentProductionService = null;
    }
}