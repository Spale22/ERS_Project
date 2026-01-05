using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PresentationServices;

public class OrderService : IOrderService
{
    IOrderRepository repo;

    public OrderService(IOrderRepository orderRepository)
    { 
        repo = orderRepository;
    }

    public bool CreateOrder(PaymentType paymentType, SaleType saleType)
    {
        if (!Enum.IsDefined(typeof(PaymentType), paymentType))
            throw new ArgumentException("Payment type not defined.");
        if (!Enum.IsDefined(typeof(SaleType), saleType))
            throw new ArgumentException("Sale type not defined.");

        Order order = new Order(saleType, paymentType, 0, 0);

        repo.AddOrder(order);

        return true;
    }
}
