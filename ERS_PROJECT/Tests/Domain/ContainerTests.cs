using Domain.Enumerations;
using Domain.Models;
using NUnit.Framework;

namespace Tests.Domain;

[TestFixture]
public class ContainerTests
{
    [Test]
    [TestCase("Container001", "Bulevar despota Stefana 5a, Novi Sad", ContainerStatus.Ready)]
    [TestCase("Container002", "Ulica cara Dusana 4, Bratunac", ContainerStatus.InTransit)]
    [TestCase("Container003", "Ulica Dzordza Vasingtona, Beograd", ContainerStatus.Delivered)]
    public void Constructor_ValidParameters_CreatesContainerCorrectly(string label, string destinationAddress, ContainerStatus status)
    {
        Guid logisticCenterId = Guid.NewGuid();

        Container container = new(label, destinationAddress, logisticCenterId, status);

        Assert.That(container, Is.Not.Null);
        Assert.That(container.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(container.Label, Is.EqualTo(label));
        Assert.That(container.DestinationAddress, Is.EqualTo(destinationAddress));
        Assert.That(container.LogisticCenterId, Is.EqualTo(logisticCenterId));
        Assert.That(container.ContainerStatus, Is.EqualTo(status));
        Assert.That(container.RobotIds, Is.Not.Null);
        Assert.That(container.RobotIds.Count, Is.EqualTo(0));
    }

    [Test]
    public void DefaultConstructor_CreatesContainerWithDefaultValues()
    {
        Container container = new();

        Assert.That(container, Is.Not.Null);
        Assert.That(container.Id, Is.EqualTo(Guid.Empty));
        Assert.That(container.Label, Is.EqualTo(string.Empty));
        Assert.That(container.DestinationAddress, Is.EqualTo(string.Empty));
        Assert.That(container.LogisticCenterId, Is.EqualTo(Guid.Empty));
        Assert.That(container.ContainerStatus, Is.EqualTo(ContainerStatus.Unknown));
        Assert.That(container.RobotIds, Is.Not.Null);
        Assert.That(container.RobotIds.Count, Is.EqualTo(0));
    }

    [Test]
    public void Constructor_GeneratesUniqueIds()
    {
        Guid logisticCenter1 = Guid.NewGuid();
        Guid logisticCenter2 = Guid.NewGuid();

        Container container1 = new("Container001", "Bulevar despota Stefana 5a", logisticCenter1, ContainerStatus.Ready);
        Container container2 = new("Container002", "Ulica Dzordza Vasingtona", logisticCenter2, ContainerStatus.Ready);

        Assert.That(container1.Id, Is.Not.EqualTo(container2.Id));
    }
}