using Domain.Database;
using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using System.Reflection.Metadata.Ecma335;

namespace Database.Repositories;

public class ContainerRepository : IContainerRepository
{
    private readonly IDatabase db;

    public ContainerRepository(IDatabase database)
    {
        db = database;
    }

    public bool AddContainer(Container container)
    {
        if (container == null)
            return false;

        if (db.Tables.Containers.Any(c => c.Id == container.Id))
            return false;

        db.Tables.Containers.Add(container);
        return true;
    }

    public bool DeleteContainer(Guid containerId)
    {
        for (int i = 0; i < db.Tables.Containers.Count; i++)
        {
            if (db.Tables.Containers[i].Id == containerId)
                return db.Tables.Containers.Remove(db.Tables.Containers[i]);
        }

        return false;
    }

    public Container GetContainerById(Guid containerId)
    {
        return db.Tables.Containers.FirstOrDefault(c => c.Id == containerId) ?? new Container();
    }

    public bool UpdateContainer(Guid containerId, Container newContainer)
    {
        if (newContainer == null)
            return false;

        for (int i = 0; i < db.Tables.Containers.Count; i++)
        {
            if (db.Tables.Containers[i].Id == containerId)
            {
                db.Tables.Containers[i] = newContainer;
                return true;
            }
        }

        return false;
    }

    public IEnumerable<Container> GetAllContainers()
            => db.Tables.Containers;

    public bool AddRobotToContainer(Guid containerId, Guid robotId)
    {
        Container container = GetContainerById(containerId);

        if (container == null || container.Id == Guid.Empty)
            return false;

        container.RobotIds.Add(robotId);

        return true;
    }

    public bool RemoveRobotFromContainer(Guid containerId, Guid robotId)
    {
        Container container = GetContainerById(containerId);

        if (container == null || container.Id == Guid.Empty)
            return false;

        return container.RobotIds.Remove(robotId);
    }

    public IEnumerable<Container> GetContainersByStatus(ContainerStatus status)
    {
        return db.Tables.Containers.Where(c => c.ContainerStatus == status);
    }

    public Container GetContainerFromLogisticCenterByStatus(Guid logisticCenterId, ContainerStatus status)
    { 
        return db.Tables.Containers.FirstOrDefault(c => c.ContainerStatus == status && c.LogisticCenterId == logisticCenterId) ?? new Container();
    }
}
