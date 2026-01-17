namespace Domain.Services;

public interface ILogisticsService
{
    public bool DeliverContainers(int numberOfRequestedContainers);
}
