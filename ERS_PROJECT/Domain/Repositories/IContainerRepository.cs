using Domain.Models;

namespace Domain.Repositories;

public interface IContainerRepository
{
    public bool AddContainer(Container container);
    public bool DeleteContainer(Guid id);
    public bool UpdateContainer(Guid id, Container newContainer);
    public Container GetContainerById(Guid id);
    public bool AddRobotToContainer(Guid id, Guid robotId);
    public bool RemoveRobotFromContainer(Guid id, Guid robotId);

}
