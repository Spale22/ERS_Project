using Domain.Models;

namespace Domain.Repositories;

public interface IContainerRepository
{
    public bool AddContainer(Container container);
    public bool DeleteContainer(Guid id);
    public bool UpdateContainer(Guid id);
    public Container GetContainerById(Guid id);

}
