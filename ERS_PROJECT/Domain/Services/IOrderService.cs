using Domain.Enumerations;
using Domain.Models;

namespace Domain.Services;

public interface IOrderService
{
    public bool CreateOrder(PaymentType paymentType, SaleType saleType);
}
