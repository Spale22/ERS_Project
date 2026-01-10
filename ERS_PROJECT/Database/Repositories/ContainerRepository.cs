using Domain.Database;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;

public class ContainerRepository : IContainerRepository
{
    IDatabase db;
    public ContainerRepository(IDatabase database)
    {
        db = database;
    }
    public bool AddContainer(Container container)
    {
        try
        {
            return db.Tables.ContainersTable.TryAdd(container.Id, container);
        }
        catch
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
        catch
        {
            return false;
        }
    }
    public Container GetContainerById(Guid id)
    {
        try
        {
            return db.Tables.ContainersTable.GetValueOrDefault(id) ?? new Container();
        }
        catch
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
        catch
        {
            return false;
        }
    }

    public bool AddRobotToContainer(Guid id, Guid robotId)
    {
        Container container = GetContainerById(id);

        if (container == null)
            return false;

        container.RobotIds.Add(robotId);

        return true;
    }

    public bool RemoveRobotFromContainer(Guid id, Guid robotId)
    {
        Container container = GetContainerById(id);

        if (container == null)
            return false;

        container.RobotIds.Remove(robotId);

        return true;
    }
}
