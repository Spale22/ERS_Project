using Domain.Enumerations;
using Domain.Models;

namespace Domain.Services;

public interface IOrderService
{
    public bool CreateOrder(string destinationAddress, PaymentType paymentType, SaleType saleType);
    public bool AddOrderItem(Guid orderId, Robot robot, int amount);
}
