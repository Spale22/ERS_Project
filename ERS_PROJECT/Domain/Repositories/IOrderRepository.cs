using Domain.Models;

namespace Domain.Repositories;

public interface IOrderRepository
{
    public bool AddOrder(Order order);
    public bool UpdateOrder(Guid orderId, Order order);
    public bool DeleteOrder(Guid orderId);
    public Order GetOrderById(Guid orderId);
    public IEnumerable<Order> GetAllOrders();
}
