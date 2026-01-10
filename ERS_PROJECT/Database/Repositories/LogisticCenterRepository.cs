using Domain.Database;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;
public class LogisticCenterRepository : ILogisticCenterRepository
{
    IDatabase db;

    public LogisticCenterRepository(IDatabase database)
    {
        db = database;
    }

    public bool AddLogisticCenter(LogisticCenter logisticCenter)
    {
        try
        {
            return db.Tables.LogisticCentersTable.TryAdd(logisticCenter.Id, logisticCenter);
        }
        catch
        {
            return false;
        }
    }

    public bool DeleteLogisticCenter(Guid id)
    {
        try
        {
            return db.Tables.LogisticCentersTable.Remove(id);
        }
        catch
        {
            return false;
        }
    }

    public LogisticCenter GetLogisticCenterById(Guid id)
    {
        try
        {
            return db.Tables.LogisticCentersTable.GetValueOrDefault(id) ?? new LogisticCenter();
        }
        catch
        {
            return new LogisticCenter();
        }
    }

    public bool UpdateLogisticCenter(Guid id, LogisticCenter newLogisticCenter)
    {
        try
        {
            if (!db.Tables.LogisticCentersTable.ContainsKey(id))
                return false;
            db.Tables.LogisticCentersTable[id] = newLogisticCenter;
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool AddContainerToLogisticCenter(Guid id, Guid containerId)
    {
        LogisticCenter logisticCenter = GetLogisticCenterById(id);

        if (logisticCenter == null)
            return false;

        logisticCenter.ContainerIds.Add(containerId);

        return true;
    }

    public bool RemoveContainerFromLogisticCenter(Guid id, Guid containerId)
    {
        LogisticCenter logisticCenter = GetLogisticCenterById(id);

        if (logisticCenter == null)
            return false;

        logisticCenter.ContainerIds.Remove(containerId);

        return true;
    }
}
