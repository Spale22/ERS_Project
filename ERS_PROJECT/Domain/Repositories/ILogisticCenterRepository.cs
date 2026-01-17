using Domain.Models;

namespace Domain.Repositories;

public interface ILogisticCenterRepository
{
    public bool AddLogisticCenter(LogisticCenter logisticCenter);
    public bool UpdateLogisticCenter(Guid centerId, LogisticCenter newLogisticCenter);
    public bool DeleteLogisticCenter(Guid centerId);
    public LogisticCenter GetLogisticCenterById(Guid centerId);
    public IEnumerable<LogisticCenter> GetAllLogisticCenters();
    public bool AddContainerToLogisticCenter(Guid centerId, Guid containerId);
    public bool RemoveContainerFromLogisticCenter(Guid centerId, Guid containerId);
    public LogisticCenter GetLogisticCenterByName(string logisticCenterName);
}
