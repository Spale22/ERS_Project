using Domain.Models;

namespace Domain.Services;

public interface ILogisticsService
{
    public IEnumerable<Container> DeliverContainers(int numberOfRequestedContainers);
}
