using Domain.Models;
using Domain.Database;
using Domain.Repositories;

namespace Database.Repositories;

public class ComponentRepository : IComponentRepository
{
    IDataBase db;
    public ComponentRepository(IDataBase database)
    {
        db = database;
    }
    public bool AddComponent(Component component)
    {
        try
        {
            return db.Tables.ComponentsTable.TryAdd(component.Id, component);
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    public bool DeleteComponent(Guid id)
    {
        try
        {
            return db.Tables.ComponentsTable.Remove(id);
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    public Component GetComponentById(Guid id)
    {
        try
        {
            return db.Tables.ComponentsTable.GetValueOrDefault(id);
        }
        catch (Exception ex)
        {
            return new Component();
        }
    }
    public bool UpdateComponent(Guid id, Component newComponent)
    {
        try
        {
            if (!db.Tables.ComponentsTable.ContainsKey(id))
                return false;
            db.Tables.ComponentsTable[id] = newComponent;
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}
