using Domain.Models;
using NUnit.Framework;

namespace Tests.Domain;

[TestFixture]
public class LogisticCenterTests
{
    [Test]
    [TestCase("Stuttgart Central", "Zone A", 1000)]
    [TestCase("Berlin Warehouse", "Zone B", 500)]
    [TestCase("Munich Hub", "Zone C", 2000)]
    public void Constructor_ValidParameters_CreatesLogisticCenterCorrectly(string name, string zone, int capacity)
    {
        LogisticCenter center = new(name, zone, capacity);

        Assert.That(center, Is.Not.Null);
        Assert.That(center.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(center.Name, Is.EqualTo(name));
        Assert.That(center.StorageZone, Is.EqualTo(zone));
        Assert.That(center.Capacity, Is.EqualTo(capacity));
        Assert.That(center.ContainerIds, Is.Not.Null);
        Assert.That(center.ContainerIds.Count, Is.EqualTo(0));
    }

    [Test]
    public void DefaultConstructor_CreatesLogisticCenterWithDefaultValues()
    {
        LogisticCenter center = new();

        Assert.That(center, Is.Not.Null);
        Assert.That(center.Id, Is.EqualTo(Guid.Empty));
        Assert.That(center.Name, Is.EqualTo(string.Empty));
        Assert.That(center.StorageZone, Is.EqualTo(string.Empty));
        Assert.That(center.Capacity, Is.EqualTo(0));
        Assert.That(center.ContainerIds, Is.Not.Null);
        Assert.That(center.ContainerIds.Count, Is.EqualTo(0));
    }

    [Test]
    public void Constructor_GeneratesUniqueIds()
    {
        LogisticCenter center1 = new("Center1", "Zone1", 100);
        LogisticCenter center2 = new("Center2", "Zone2", 200);

        Assert.That(center1.Id, Is.Not.EqualTo(center2.Id));
    }
}