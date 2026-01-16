using Domain.Enumerations;
using Domain.Models;
using NUnit.Framework;

namespace Tests.Domain;

[TestFixture]
public class ComponentTests
{
    [Test]
    [TestCase("Servo Motor", 95.5, "Aluminum", "Germany", ComponentStatus.Tested)]
    [TestCase("Sensor Array", 87.2, "Silicon", "Japan", ComponentStatus.Ordered)]
    [TestCase("Control Unit", 99.1, "Steel", "USA", ComponentStatus.Installed)]
    public void Constructor_ValidParameters_CreatesComponentCorrectly(string name, double precision, string material, string country, ComponentStatus status)
    {
        Component component = new(name, precision, material, country, status);

        Assert.That(component, Is.Not.Null);
        Assert.That(component.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(component.Name, Is.EqualTo(name));
        Assert.That(component.ManufactureMaterial, Is.EqualTo(material));
        Assert.That(component.ManufactureCountry, Is.EqualTo(country));
        Assert.That(component.CStatus, Is.EqualTo(status));
    }

    [Test]
    public void DefaultConstructor_CreatesComponentWithDefaultValues()
    {
        Component component = new();

        Assert.That(component, Is.Not.Null);
        Assert.That(component.Id, Is.EqualTo(Guid.Empty));
        Assert.That(component.Name, Is.EqualTo(string.Empty));
        Assert.That(component.PrecisionLevel, Is.EqualTo(0));
        Assert.That(component.ManufactureMaterial, Is.EqualTo(string.Empty));
        Assert.That(component.ManufactureCountry, Is.EqualTo(string.Empty));
        Assert.That(component.CStatus, Is.EqualTo(ComponentStatus.Unknown));
    }

    [Test]
    public void Constructor_GeneratesUniqueIds()
    {
        Component component1 = new("Component1", 90.0, "Material1", "Country1", ComponentStatus.Tested);
        Component component2 = new("Component2", 85.0, "Material2", "Country2", ComponentStatus.Installed);

        Assert.That(component1.Id, Is.Not.EqualTo(component2.Id));
    }
}