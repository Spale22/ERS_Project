using Domain.Models;
using Domain.Database;
using Domain.Repositories;

namespace Database.Repositories;

public class ContainerRepository : IContainerRepository
{
    IDataBase db;
    public ContainerRepository(IDataBase database)
    {
        db = database;
    }
    public bool AddContainer(Container container)
    {
        try
        {
            return db.Tables.ContainersTable.TryAdd(container.Id, container);
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    public bool DeleteContainer(Guid id)
    {
        try
        {
            return db.Tables.ContainersTable.Remove(id);
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    public Container GetContainerById(Guid id)
    {
        try
        {
            return db.Tables.ContainersTable.GetValueOrDefault(id);
        }
        catch (Exception ex)
        {
            return new Container();
        }
    }
    public bool UpdateContainer(Guid id, Container newContainer)
    {
        try
        {
            if (!db.Tables.ContainersTable.ContainsKey(id))
                return false;
            db.Tables.ContainersTable[id] = newContainer;
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}
