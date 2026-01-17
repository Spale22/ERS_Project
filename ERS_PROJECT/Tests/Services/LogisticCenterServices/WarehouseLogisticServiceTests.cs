using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.LogisticCenterServices;

namespace Tests.Services.LogisticCenterServices;

[TestFixture]
public class WarehouseLogisticServiceTests
{
    private Mock<ILoggerService> _loggerService;
    private Mock<IContainerRepository> _containerRepository;
    private WarehouseLogisticService _warehouseLogisticService;

    public WarehouseLogisticServiceTests()
    {
        _loggerService = new Mock<ILoggerService>();
        _containerRepository = new Mock<IContainerRepository>();
        _warehouseLogisticService = new WarehouseLogisticService(_containerRepository.Object, _loggerService.Object);
    }

    [SetUp]
    public void Setup()
    {
        _loggerService = new Mock<ILoggerService>();
        _containerRepository = new Mock<IContainerRepository>();
        _warehouseLogisticService = new WarehouseLogisticService(_containerRepository.Object, _loggerService.Object);
    }

    [Test]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void DeliverContainers_ValidRequest_DeliversContainersSuccessfully(int numberOfContainers)
    {
        var containers = new List<Container>();

        for (int i = 0; i < numberOfContainers; i++)
        {
            var container = new Container($"Container{i + 1}", "Test Address", Guid.NewGuid(), ContainerStatus.InTransit);
            containers.Add(container);
        }

        _containerRepository
            .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
            .Returns(containers);

        foreach (var container in containers)
        {
            _containerRepository
                .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
                .Returns(true);
        }

        var result = _warehouseLogisticService.DeliverContainers(numberOfContainers);

        Assert.That(result, Is.True);

        foreach (var container in containers)
        {
            _containerRepository.Verify(
                x => x.UpdateContainer(container.Id, It.Is<Container>(c => c.ContainerStatus == ContainerStatus.Delivered)),
                Times.Once
            );

            _loggerService.Verify(
                x => x.Log(LogType.INFO, $"[WarehouseLogisticService] Container {container.Id} delivered successfully."),
                Times.Once
            );
        }
    }

    [Test]
    public void DeliverContainers_NoContainersReady_ReturnsFalse()
    {
        _containerRepository
            .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
            .Returns(new List<Container>());

        var result = _warehouseLogisticService.DeliverContainers(1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "[WarehouseLogisticService] No containers are ready for delivery."),
            Times.Once
        );
    }

    [Test]
    public void DeliverContainers_RequestMoreThanAvailable_DeliversAvailableAndLogsWarning()
    {
        var container = new Container("Container1", "Test Address", Guid.NewGuid(), ContainerStatus.InTransit);
        var containers = new List<Container> { container };

        _containerRepository
            .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
            .Returns(containers);

        _containerRepository
            .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
            .Returns(true);

        var result = _warehouseLogisticService.DeliverContainers(5);

        Assert.That(result, Is.True);

        _loggerService.Verify(
            x => x.Log(LogType.WARNING, "[WarehouseLogisticService] Requested number of containers exceeds available ready containers."),
            Times.Once
        );
    }

    [Test]
    public void DeliverContainers_ExceedsMaxPerShipment_DeliversUpToMax()
    {
        var containers = new List<Container>();

        for (int i = 0; i < 5; i++)
        {
            var container = new Container($"Container{i + 1}", "Test Address", Guid.NewGuid(), ContainerStatus.InTransit);
            containers.Add(container);
        }

        _containerRepository
            .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
            .Returns(containers);

        foreach (var container in containers)
        {
            _containerRepository
                .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
                .Returns(true);
        }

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
        var container = new Container("Container1", "Test Address", Guid.NewGuid(), ContainerStatus.InTransit);
        var containers = new List<Container> { container };

        _containerRepository
            .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
            .Returns(containers);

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
    public void DeliverContainers_EmptyRepository_ReturnsFalse()
    {
        _containerRepository
            .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
            .Returns(new List<Container>());

        var result = _warehouseLogisticService.DeliverContainers(1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "[WarehouseLogisticService] No containers are ready for delivery."),
            Times.Once
        );
    }
}