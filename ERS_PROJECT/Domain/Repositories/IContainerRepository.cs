using Domain.Models;
using System.Data;

namespace Domain.Repositories;

public interface IContainerRepository
{
    public bool AddContainer(Container container);
    public bool DeleteContainer(Guid id);
    public bool UpdateContainer(Guid id, Container newContainer);
    public Container GetContainerById(Guid id);

}
