using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.ApplicationServices;

namespace Tests.Services.ApplicationServices;

[TestFixture]
public class WarehouseLogisticServiceTests
{
    private Mock<ILoggerService> _loggerService;
    private Mock<ILogisticCenterRepository> _logisticCenterRepository;
    private Mock<IContainerRepository> _containerRepository;
    private WarehouseLogisticService _warehouseLogisticService;

    [SetUp]
    public void Setup()
    {
        _loggerService = new Mock<ILoggerService>();
        _logisticCenterRepository = new Mock<ILogisticCenterRepository>();
        _containerRepository = new Mock<IContainerRepository>();
        _warehouseLogisticService = new WarehouseLogisticService(_loggerService.Object, _logisticCenterRepository.Object, _containerRepository.Object);
    }

    [Test]
    public void MaxContainersPerShipment_ReturnsCorrectValue()
    {
        Assert.That(_warehouseLogisticService.MaxContainersPerShipment, Is.EqualTo(3));
    }

    [Test]
    public void PreparationTimePerContainer_ReturnsCorrectValue()
    {
        Assert.That(_warehouseLogisticService.PreparationTimePerContainer, Is.EqualTo(2.5));
    }

    [Test]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void DeliverContainers_ValidRequest_DeliversContainersSuccessfully(int numberOfContainers)
    {
        var logisticCenter = new LogisticCenter("Test Center", "Zone A", 100);
        var containers = new List<Container>();
        
        for (int i = 0; i < numberOfContainers; i++)
        {
            var container = new Container($"Container{i + 1}", "Test Address", logisticCenter.Id, ContainerStatus.InTransit);
            containers.Add(container);
            logisticCenter.ContainerIds.Add(container.Id);
        }

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        foreach (var container in containers)
        {
            _containerRepository
                .Setup(x => x.GetContainerById(container.Id))
                .Returns(container);
            _containerRepository
                .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
                .Returns(true);
        }

        var result = _warehouseLogisticService.DeliverContainers(numberOfContainers);

        Assert.That(result, Is.True);

        foreach (var container in containers)
        {
            Assert.That(container.ContainerStatus, Is.EqualTo(ContainerStatus.Delivered));

            _containerRepository.Verify(
                x => x.UpdateContainer(container.Id, It.Is<Container>(c => c.ContainerStatus == ContainerStatus.Delivered)),
                Times.Once
            );

            _loggerService.Verify(
                x => x.Log(LogType.INFO, $"Container {container.Id} delivered successfully."),
                Times.Once
            );
        }
    }

    [Test]
    public void DeliverContainers_NoContainersReady_ReturnsFalse()
    {
        var logisticCenter = new LogisticCenter("Test Center", "Zone A", 100);
        var container = new Container("Container1", "Test Address", logisticCenter.Id, ContainerStatus.Ready); // Not InTransit
        logisticCenter.ContainerIds.Add(container.Id);

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        _containerRepository
            .Setup(x => x.GetContainerById(container.Id))
            .Returns(container);

        var result = _warehouseLogisticService.DeliverContainers(1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "No containers are ready for delivery."),
            Times.Once
        );
    }

    [Test]
    public void DeliverContainers_RequestMoreThanAvailable_DeliversAvailableAndLogsWarning()
    {
        var logisticCenter = new LogisticCenter("Test Center", "Zone A", 100);
        var container = new Container("Container1", "Test Address", logisticCenter.Id, ContainerStatus.InTransit);
        logisticCenter.ContainerIds.Add(container.Id);

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        _containerRepository
            .Setup(x => x.GetContainerById(container.Id))
            .Returns(container);
        _containerRepository
            .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
            .Returns(true);

        var result = _warehouseLogisticService.DeliverContainers(5); 

        Assert.That(result, Is.True);

        _loggerService.Verify(
            x => x.Log(LogType.WARNING, "Requested number of containers exceeds available ready containers."),
            Times.Once
        );
    }

    [Test]
    public void DeliverContainers_ExceedsMaxPerShipment_DeliversUpToMax()
    {
        var logisticCenter = new LogisticCenter("Test Center", "Zone A", 100);
        var containers = new List<Container>();
        
        for (int i = 0; i < 5; i++)
        {
            var container = new Container($"Container{i + 1}", "Test Address", logisticCenter.Id, ContainerStatus.InTransit);
            containers.Add(container);
            logisticCenter.ContainerIds.Add(container.Id);
            
            _containerRepository
                .Setup(x => x.GetContainerById(container.Id))
                .Returns(container);
            _containerRepository
                .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
                .Returns(true);
        }

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        var result = _warehouseLogisticService.DeliverContainers(5);

        Assert.That(result, Is.True);

        _containerRepository.Verify(
            x => x.UpdateContainer(It.IsAny<Guid>(), It.Is<Container>(c => c.ContainerStatus == ContainerStatus.Delivered)),
            Times.Exactly(3)
        );
    }

    [Test]
    public void DeliverContainers_UpdateContainerFails_ReturnsFalse()
    {
        var logisticCenter = new LogisticCenter("Test Center", "Zone A", 100);
        var container = new Container("Container1", "Test Address", logisticCenter.Id, ContainerStatus.InTransit);
        logisticCenter.ContainerIds.Add(container.Id);

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        _containerRepository
            .Setup(x => x.GetContainerById(container.Id))
            .Returns(container);
        _containerRepository
            .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
            .Returns(false); 

        var result = _warehouseLogisticService.DeliverContainers(1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "Failed to update container status to Delivered."),
            Times.Once
        );
    }

    [Test]
    public void DeliverContainers_EmptyLogisticCenters_ReturnsFalse()
    {
        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter>());

        var result = _warehouseLogisticService.DeliverContainers(1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "No containers are ready for delivery."),
            Times.Once
        );
    }

    [TearDown]
    public void TearDown()
    {
        _loggerService = null;
        _logisticCenterRepository = null;
        _containerRepository = null;
        _warehouseLogisticService = null;
    }
}