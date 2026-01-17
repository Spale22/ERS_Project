using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Domain.Constants;

namespace Services.LogisticCenterServices;

public class WarehouseLogisticService : ILogisticsService
{
    private readonly ILoggerService logger;
    private readonly IContainerRepository containerRepository;

    public WarehouseLogisticService(ILoggerService _logger, IContainerRepository _containerRepository)
    {
        logger = _logger;
        containerRepository = _containerRepository;
    }
    public bool DeliverContainers(int numberOfRequestedContainers)
    {
        List<Container> readyContainers = containerRepository.GetContainersByStatus(ContainerStatus.InTransit).ToList();
        
        if (numberOfRequestedContainers > readyContainers.Count)
            logger.Log(LogType.WARNING, "[WarehouseLogisticService] Requested number of containers exceeds available ready containers.");
        for (int i = 0; i < numberOfRequestedContainers; i++)
        {
            if (readyContainers.Count == 0)
            {
                logger.Log(LogType.INFO, "[WarehouseLogisticService] No containers are ready for delivery.");
                return false;
            }
            if (i >= readyContainers.Count || i >= WarehouseDistributionCenterParameters.MaxContainersPerShipment)
                break;
            Container containerToDeliver = readyContainers[i];
            Thread.Sleep((int)(WarehouseDistributionCenterParameters.PreparationTimePerContainer * 1000));
            containerToDeliver.ContainerStatus = ContainerStatus.Delivered;
            if (!containerRepository.UpdateContainer(containerToDeliver.Id, containerToDeliver))
            {
                logger.Log(LogType.ERROR, "Failed to update container status to Delivered.");
                return false;
            }
            logger.Log(LogType.INFO, $"[WarehouseLogisticService] Container {containerToDeliver.Id} delivered successfully.");
        }
        return true;
    }
}