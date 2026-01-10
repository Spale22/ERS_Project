using Domain.Models;

namespace Domain.Repositories;

public interface ILogisticCenterRepository
{
    public bool AddLogisticCenter(LogisticCenter logisticCenter);
    public bool UpdateLogisticCenter(Guid id, LogisticCenter newLogisticCenter);
    public bool DeleteLogisticCenter(Guid id);
    public LogisticCenter GetLogisticCenterById(Guid id);
    public bool AddContainerToLogisticCenter(Guid id, Guid containerId);
    public bool RemoveContainerFromLogisticCenter(Guid id, Guid containerId);
}
