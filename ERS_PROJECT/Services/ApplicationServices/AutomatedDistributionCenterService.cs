using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.ApplicationServices;

public class AutomatedDistributionCenterService : ILogisticsService
{
    private readonly ILoggerService logger;
    private readonly ILogisticCenterRepository logisticCenterRepository;
    private readonly IContainerRepository containerRepository;

    public AutomatedDistributionCenterService(ILoggerService _logger, ILogisticCenterRepository _logisticCenterRepository, IContainerRepository _containerRepository)
    {
        logger = _logger;
        logisticCenterRepository = _logisticCenterRepository;
        containerRepository = _containerRepository;
    }

    public int MaxContainersPerShipment
    {
        get { return 8; }
    }

    public double PreparationTimePerContainer
    {
        get { return 0.2; }
    }

    private List<Container> GetContainersReadyForDelivery()
    {
        List<Container> readyForDelivery = new List<Container>();
        List<LogisticCenter> logisticCenters = logisticCenterRepository.GetAllLogisticCenters().ToList();

        foreach (LogisticCenter lc in logisticCenters)
        {
            foreach (Guid containerId in lc.ContainerIds)
            {
                Container container = containerRepository.GetContainerById(containerId);
                if (container.ContainerStatus == ContainerStatus.InTransit)
                    readyForDelivery.Add(container);
            }
        }
        return readyForDelivery;
    }
    public bool DeliverContainers(int numberOfRequestedContainers)
    {
        List<Container> readyContainers = GetContainersReadyForDelivery();
        for (int i = 0; i < numberOfRequestedContainers; i++)
        {
            if (readyContainers.Count == 0)
            {
                logger.Log(LogType.INFO, "No containers are ready for delivery.");
                return false;
            }
            if (numberOfRequestedContainers > readyContainers.Count)
                logger.Log(LogType.WARNING, "Requested number of containers exceeds available ready containers.");
            if (i >= readyContainers.Count || i > MaxContainersPerShipment)
                break;
            Container containerToDeliver = readyContainers[i];
            Thread.Sleep((int)(PreparationTimePerContainer * 1000));
            containerToDeliver.ContainerStatus = ContainerStatus.Delivered;
            if (!containerRepository.UpdateContainer(containerToDeliver.Id, containerToDeliver))
            {
                logger.Log(LogType.ERROR, "Failed to update container status to Delivered.");
                return false;
            }
            logger.Log(LogType.INFO, $"Container {containerToDeliver.Id} delivered successfully.");
        }
        return true;
    }
}
