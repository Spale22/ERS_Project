using Domain.Enumerations;
using Domain.Models;

namespace Domain.Services;

public interface IOrderService
{
    public string GetOrderedRobotModelName(Guid robotId);
    public bool CreateOrder(string destinationAddress, PaymentType paymentType, SaleType saleType, List<OrderItem> items);
}
