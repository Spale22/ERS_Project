using Domain.Models;

namespace Domain.Repositories;

public interface IComponentRepository
{
    public bool AddComponent(Component component);
    public bool UpdateComponent(Guid id, Component newComponent);
    public bool DeleteComponent(Guid id);
    public Component GetComponentById(Guid id);
}
