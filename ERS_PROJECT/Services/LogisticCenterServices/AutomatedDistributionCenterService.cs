using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Domain.Constants;

namespace Services.LogisticCenterServices;

public class AutomatedDistributionCenterService : ILogisticsService
{
    private readonly ILoggerService logger;
    private readonly IContainerRepository containerRepository;

    public AutomatedDistributionCenterService(IContainerRepository _containerRepository, ILoggerService _logger)
    {
        logger = _logger;
        containerRepository = _containerRepository;
    }
    public bool DeliverContainers(int numberOfRequestedContainers)
    {
        List<Container> readyContainers = containerRepository.GetContainersByStatus(ContainerStatus.InTransit).ToList();
        if (numberOfRequestedContainers > readyContainers.Count)
            logger.Log(LogType.WARNING, "[AutomatedDistributionCenterService] Requested number of containers exceeds available ready containers.");
        for (int i = 0; i < numberOfRequestedContainers; i++)
        {
            if (readyContainers.Count == 0)
            {
                logger.Log(LogType.INFO, "[AutomatedDistributionCenterService] No containers are ready for delivery.");
                return false;
            }
            if (i >= readyContainers.Count || i >= AutomatedDistributionCenterParameters.MaxContainersPerShipment)
                break;
            Container containerToDeliver = readyContainers[i];
            Thread.Sleep((int)(AutomatedDistributionCenterParameters.PreparationTimePerContainer * 1000));
            containerToDeliver.ContainerStatus = ContainerStatus.Delivered;
            if (!containerRepository.UpdateContainer(containerToDeliver.Id, containerToDeliver))
            {
                logger.Log(LogType.ERROR, "[AutomatedDistributionCenterService] Failed to update container status to Delivered.");
                return false;
            }
            logger.Log(LogType.INFO, $"[AutomatedDistributionCenterService] Container {containerToDeliver.Id} delivered successfully.");
        }
        return true;
    }
}
