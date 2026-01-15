namespace Domain.Services;

public interface ILogisticsService
{
    public bool DeliverContainers(int numberOfRequestedContainers);

    public int MaxContainersPerShipment { get; }

    public double PreparationTimePerContainer { get; }
}
