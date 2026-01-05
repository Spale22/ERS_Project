using Domain.Enumerations;

namespace Domain.Services;

public interface IOrderService
{
    public bool CreateOrder(PaymentType paymentType, SaleType saleType);
}
