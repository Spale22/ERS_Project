namespace Domain.Services;

public interface IPackagingService
{
    public bool PackageOrder(Guid orderId, Guid logisticCenterId);
    public bool ShipCointainer(Guid cointainerId);
}
