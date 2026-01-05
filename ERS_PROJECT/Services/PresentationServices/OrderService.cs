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
        if (!Enum.IsDefined(typeof(PaymentType), paymentType) || !Enum.IsDefined(typeof(SaleType), saleType))
            return false;

        Order order = new Order(saleType, paymentType, 0, 0);

        repo.AddOrder(order);

        return true;
    }
}
