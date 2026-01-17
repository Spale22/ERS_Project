using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.LogisticCenterServices;

namespace Tests.Services.LogisticCenterServices;

[TestFixture]
public class AutomatedDistributionCenterTests
{
    private Mock<ILoggerService> _loggerService;
    private Mock<ILogisticCenterRepository> _logisticCenterRepository;
    private Mock<IContainerRepository> _containerRepository;
    private AutomatedDistributionCenterService _automatedDistributionCenter;

    public AutomatedDistributionCenterTests()
    {
        _loggerService = new Mock<ILoggerService>();
        _logisticCenterRepository = new Mock<ILogisticCenterRepository>();
        _containerRepository = new Mock<IContainerRepository>();
        _automatedDistributionCenter = new AutomatedDistributionCenterService(_containerRepository.Object, _loggerService.Object);
    }

    [SetUp]
    public void Setup()
    {
        _loggerService = new Mock<ILoggerService>();
        _logisticCenterRepository = new Mock<ILogisticCenterRepository>();
        _containerRepository = new Mock<IContainerRepository>();
        _automatedDistributionCenter = new AutomatedDistributionCenterService(_containerRepository.Object, _loggerService.Object);
    }

    [Test]
    [TestCase(1)]
    [TestCase(5)]
    [TestCase(8)]
    public void DeliverContainers_ValidRequest_DeliversContainersSuccessfully(int numberOfContainers)
    {
        var logisticCenter = new LogisticCenter("Automated Center", "Zone B", 200);
        var containers = new List<Container>();

        for (int i = 0; i < numberOfContainers; i++)
        {
            var container = new Container($"AutoContainer{i + 1}", "Automated Address", Guid.NewGuid(), ContainerStatus.InTransit);
            containers.Add(container);
            logisticCenter.ContainerIds.Add(container.Id);
        }

        _containerRepository
            .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
            .Returns(containers);

        foreach (var container in containers)
        {
            _containerRepository
                .Setup(x => x.GetContainerById(container.Id))
                .Returns(container);
            _containerRepository
                .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
                .Returns(true);
        }

        var result = _automatedDistributionCenter.DeliverContainers(numberOfContainers);

        Assert.That(result, Is.True);

        foreach (var container in containers)
        {
            Assert.That(container.ContainerStatus, Is.EqualTo(ContainerStatus.Delivered));

            _containerRepository.Verify(
                x => x.UpdateContainer(container.Id, It.Is<Container>(c => c.ContainerStatus == ContainerStatus.Delivered)),
                Times.Once
            );

            _loggerService.Verify(
                x => x.Log(LogType.INFO, $"[AutomatedDistributionCenterService] Container {container.Id} delivered successfully."),
                Times.Once
            );
        }
    }

    [Test]
    public void DeliverContainers_NoContainersReady_ReturnsFalse()
    {
        var logisticCenter = new LogisticCenter("Automated Center", "Zone B", 200);
        var container = new Container("Container1", "Test Address", logisticCenter.Id, ContainerStatus.Ready);
        logisticCenter.ContainerIds.Add(container.Id);

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        _containerRepository
            .Setup(x => x.GetContainerById(container.Id))
            .Returns(container);

        var result = _automatedDistributionCenter.DeliverContainers(1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.INFO, "[AutomatedDistributionCenterService] No containers are ready for delivery."),
            Times.Once
        );
    }

    [Test]
    public void DeliverContainers_RequestMoreThanAvailable_DeliversAvailableAndLogsWarning()
    {
        var logisticCenter = new LogisticCenter("Automated Center", "Zone B", 200);
        var containers = new List<Container>
        {
            new Container("Container1", "Address1", logisticCenter.Id, ContainerStatus.InTransit),
            new Container("Container2", "Address2", logisticCenter.Id, ContainerStatus.InTransit)
        };

        foreach (var container in containers)
        {
            logisticCenter.ContainerIds.Add(container.Id);
            _containerRepository
                .Setup(x => x.GetContainerById(container.Id))
                .Returns(container);
            _containerRepository
                .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
                .Returns(true);
        }

        _containerRepository
           .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
           .Returns(containers);

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        var result = _automatedDistributionCenter.DeliverContainers(5);

        Assert.That(result, Is.True);

        _loggerService.Verify(
            x => x.Log(LogType.WARNING, "[AutomatedDistributionCenterService] Requested number of containers exceeds available ready containers."),
            Times.Once
        );

        _containerRepository.Verify(
            x => x.UpdateContainer(It.IsAny<Guid>(), It.Is<Container>(c => c.ContainerStatus == ContainerStatus.Delivered)),
            Times.Exactly(2)
        );
    }

    [Test]
    public void DeliverContainers_ExceedsMaxPerShipment_DeliversUpToMax()
    {
        var logisticCenter = new LogisticCenter("Automated Center", "Zone B", 200);
        var containers = new List<Container>();

        for (int i = 0; i < 10; i++)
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

        _containerRepository
           .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
           .Returns(containers);

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        var result = _automatedDistributionCenter.DeliverContainers(10);

        Assert.That(result, Is.True);

        _containerRepository.Verify(
            x => x.UpdateContainer(It.IsAny<Guid>(), It.Is<Container>(c => c.ContainerStatus == ContainerStatus.Delivered)),
            Times.Exactly(8)
        );
    }

    [Test]
    public void DeliverContainers_UpdateContainerFails_ReturnsFalse()
    {
        var logisticCenter = new LogisticCenter("Automated Center", "Zone B", 200);
        var container = new Container("Container1", "Test Address", logisticCenter.Id, ContainerStatus.InTransit);
        logisticCenter.ContainerIds.Add(container.Id);

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { logisticCenter });

        _containerRepository
           .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
           .Returns(new List<Container> { container });

        _containerRepository
            .Setup(x => x.GetContainerById(container.Id))
            .Returns(container);

        _containerRepository
            .Setup(x => x.UpdateContainer(container.Id, It.IsAny<Container>()))
            .Returns(false);

        var result = _automatedDistributionCenter.DeliverContainers(1);

        Assert.That(result, Is.False);

        _loggerService.Verify(
            x => x.Log(LogType.ERROR, "[AutomatedDistributionCenterService] Failed to update container status to Delivered."),
            Times.Once
        );
    }

    [Test]
    public void DeliverContainers_MultipleLogisticCenters_ProcessesAllCenters()
    {
        var center1 = new LogisticCenter("Center 1", "Zone A", 100);
        var center2 = new LogisticCenter("Center 2", "Zone B", 150);

        var container1 = new Container("Container1", "Address1", center1.Id, ContainerStatus.InTransit);
        var container2 = new Container("Container2", "Address2", center2.Id, ContainerStatus.InTransit);

        center1.ContainerIds.Add(container1.Id);
        center2.ContainerIds.Add(container2.Id);

        _logisticCenterRepository
            .Setup(x => x.GetAllLogisticCenters())
            .Returns(new List<LogisticCenter> { center1, center2 });

        _containerRepository.Setup(x => x.GetContainerById(container1.Id)).Returns(container1);
        _containerRepository.Setup(x => x.GetContainerById(container2.Id)).Returns(container2);
        _containerRepository.Setup(x => x.UpdateContainer(It.IsAny<Guid>(), It.IsAny<Container>())).Returns(true);

        _containerRepository
           .Setup(x => x.GetContainersByStatus(ContainerStatus.InTransit))
           .Returns(new List<Container> { container1, container2 });

        var result = _automatedDistributionCenter.DeliverContainers(2);

        Assert.That(result, Is.True);

        _containerRepository.Verify(
            x => x.UpdateContainer(It.IsAny<Guid>(), It.Is<Container>(c => c.ContainerStatus == ContainerStatus.Delivered)),
            Times.Exactly(2)
        );
    }
}