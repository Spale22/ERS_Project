using Domain.Enumerations;
using Domain.Models;

namespace Domain.Repositories;

public interface IContainerRepository
{
    public bool AddContainer(Container container);
    public bool DeleteContainer(Guid containerId);
    public bool UpdateContainer(Guid containerId, Container newContainer);
    public Container GetContainerById(Guid containerId);
    public IEnumerable<Container> GetAllContainers();
    public bool AddRobotToContainer(Guid containerId, Guid robotId);
    public bool RemoveRobotFromContainer(Guid containerId, Guid robotId);
    public IEnumerable<Container> GetContainersByStatus(ContainerStatus status);
    public Container GetContainerFromLogisticCenterByStatus(Guid logisticCenterId, ContainerStatus status);
}
