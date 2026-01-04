using Domain.Models;

namespace Domain.Repositories;

public interface ILogisticCenterRepository
{
    public bool AddLogisticCenter(LogisticCenter logisticCenter);
    public bool UpdateLogisticCenter(Guid id);
    public bool DeleteLogisticCenter(Guid id);
    public LogisticCenter GetLogisticCenterById(Guid id);
}
