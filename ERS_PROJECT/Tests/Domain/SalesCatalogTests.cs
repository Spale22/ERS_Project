using Domain.Enumerations;
using Domain.Models;
using NUnit.Framework;

namespace Tests.Domain;

[TestFixture]
public class SalesCatalogTests
{
    [Test]
    public void Constructor_WithRobotList_CreatesCatalogCorrectly()
    {
        List<Robot> robots = new()
        {
            new Robot("Robot1", 1000, RobotPurpose.Welding, RobotSize.Small, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now),
            new Robot("Robot2", 1500, RobotPurpose.Assembly, RobotSize.Large, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now)
        };

        SalesCatalog catalog = new(Guid.NewGuid(), robots);

        Assert.That(catalog, Is.Not.Null);
        Assert.That(catalog.CatalogId, Is.Not.EqualTo(Guid.Empty));
        Assert.That(catalog.Robots, Is.EqualTo(robots));
        Assert.That(catalog.Robots.Count, Is.EqualTo(2));
    }

    [Test]
    public void DefaultConstructor_CreatesCatalogWithDefaultValues()
    {
        SalesCatalog catalog = new();

        Assert.That(catalog, Is.Not.Null);
        Assert.That(catalog.CatalogId, Is.EqualTo(Guid.Empty));
        Assert.That(catalog.Robots, Is.Not.Null);
        Assert.That(catalog.Robots.Count, Is.EqualTo(0));
    }

    [Test]
    public void Constructor_WithEmptyList_CreatesCatalogCorrectly()
    {
        List<Robot> robots = new();

        SalesCatalog catalog = new(Guid.NewGuid(), robots);

        Assert.That(catalog, Is.Not.Null);
        Assert.That(catalog.CatalogId, Is.Not.EqualTo(Guid.Empty));
        Assert.That(catalog.Robots, Is.EqualTo(robots));
        Assert.That(catalog.Robots.Count, Is.EqualTo(0));
    }

    [Test]
    public void Constructor_GeneratesUniqueIds()
    {
        List<Robot> robots1 = new();
        List<Robot> robots2 = new();

        SalesCatalog catalog1 = new(Guid.NewGuid(), robots1);
        SalesCatalog catalog2 = new(Guid.NewGuid(), robots2);

        Assert.That(catalog1.CatalogId, Is.Not.EqualTo(catalog2.CatalogId));
    }
}