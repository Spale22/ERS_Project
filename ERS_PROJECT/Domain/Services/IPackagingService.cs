using Domain.Models;

namespace Domain.Services;

public interface IPackagingService
{
    public bool PackageOrder(Guid orderId, Guid logisticCenterId);
    public bool ShipCointainer(Container container);
}
