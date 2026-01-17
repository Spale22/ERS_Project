using Domain.Database;
using Domain.Models;
using Domain.Repositories;
using System.Dynamic;

namespace Database.Repositories;

public class LogisticCenterRepository : ILogisticCenterRepository
{
    private readonly IDatabase db;

    public LogisticCenterRepository(IDatabase database)
    {
        db = database;
    }

    public bool AddLogisticCenter(LogisticCenter logisticCenter)
    {
        if (logisticCenter == null)
            return false;

        if (db.Tables.LogisticCenters.Any(lc => lc.Id == logisticCenter.Id))
            return false;

        db.Tables.LogisticCenters.Add(logisticCenter);
        return true;
    }

    public bool DeleteLogisticCenter(Guid centerId)
    {
        for (int i = 0; i < db.Tables.LogisticCenters.Count; i++)
        {
            if (db.Tables.LogisticCenters[i].Id == centerId)
                return db.Tables.LogisticCenters.Remove(db.Tables.LogisticCenters[i]);
        }

        return false;
    }

    public LogisticCenter GetLogisticCenterById(Guid centerId)
    {
        return db.Tables.LogisticCenters.FirstOrDefault(lc => lc.Id == centerId) ?? new LogisticCenter();
    }

    public bool UpdateLogisticCenter(Guid centerId, LogisticCenter newLogisticCenter)
    {
        if (newLogisticCenter == null)
            return false;

        for (int i = 0; i < db.Tables.LogisticCenters.Count; i++)
        {
            if (db.Tables.LogisticCenters[i].Id == centerId)
            {
                db.Tables.LogisticCenters[i] = newLogisticCenter;
                return true;
            }
        }

        return false;
    }

    public bool AddContainerToLogisticCenter(Guid centerId, Guid containerId)
    {
        LogisticCenter logisticCenter = GetLogisticCenterById(centerId);

        if (logisticCenter == null || logisticCenter.Id == Guid.Empty)
            return false;

        logisticCenter.ContainerIds.Add(containerId);

        return true;
    }

    public bool RemoveContainerFromLogisticCenter(Guid centerId, Guid containerId)
    {
        LogisticCenter logisticCenter = GetLogisticCenterById(centerId);

        if (logisticCenter == null || logisticCenter.Id == Guid.Empty)
            return false;

        return logisticCenter.ContainerIds.Remove(containerId);
    }

    public IEnumerable<LogisticCenter> GetAllLogisticCenters()
    {
        return db.Tables.LogisticCenters;
    }

    public LogisticCenter GetLogisticCenterByName(string logisticCenterName)
    {
        return db.Tables.LogisticCenters.FirstOrDefault(c => c.Name == logisticCenterName) ?? new LogisticCenter();
    }
}
