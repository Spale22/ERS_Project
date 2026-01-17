using Domain.Enumerations;
using Domain.Models;

namespace Domain.Repositories;

public interface IComponentRepository
{
    public bool AddComponent(Component component);
    public bool UpdateComponent(Guid componentId, Component newComponent);
    public bool DeleteComponent(Guid componentId);
    public Component GetComponentById(Guid componentId);
    public IEnumerable<Component> GetComponentsByName(string componentName);
    public Component GetComponentsByNameAndStatus(string componentName, ComponentStatus status);
}
