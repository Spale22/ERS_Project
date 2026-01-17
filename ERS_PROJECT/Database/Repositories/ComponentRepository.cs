using Domain.Database;
using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;

public class ComponentRepository : IComponentRepository
{
    private readonly IDatabase db;

    public ComponentRepository(IDatabase database)
    {
        db = database;
    }

    public bool AddComponent(Component component)
    {
        if (component == null)
            return false;

        if (db.Tables.Components.Any(c => c.Id == component.Id))
            return false;

        db.Tables.Components.Add(component);
        return true;
    }

    public bool DeleteComponent(Guid id)
    {
        for (int i = 0; i < db.Tables.Components.Count; i++)
        {
            if (db.Tables.Components[i].Id == id)
                return db.Tables.Components.Remove(db.Tables.Components[i]);
        }

        return false;
    }

    public Component GetComponentById(Guid id)
    {
        return db.Tables.Components.FirstOrDefault(c => c.Id == id) ?? new Component();
    }

    public bool UpdateComponent(Guid id, Component newComponent)
    {
        if (newComponent == null)
            return false;

        for (int i = 0; i < db.Tables.Components.Count; i++)
        {
            if (db.Tables.Components[i].Id == id)
            {
                db.Tables.Components[i] = newComponent;
                return true;
            }
        }

        return false;
    }
    public IEnumerable<Component> GetComponentsByName(string componentName)
    {
        if (string.IsNullOrWhiteSpace(componentName))
            return Enumerable.Empty<Component>();

        return db.Tables.Components.Where(c => string.Equals(c.Name, componentName));
    }

    public Component GetComponentsByNameAndStatus(string componentName, ComponentStatus status)
    {
        if (string.IsNullOrWhiteSpace(componentName))
            return new Component();

        List<Component> components = GetComponentsByName(componentName).ToList();

        Component component = components.FirstOrDefault(c => c.CStatus == status) ?? new Component();

        return component;
    }
}

