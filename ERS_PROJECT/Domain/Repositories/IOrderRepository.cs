using Domain.Models;

namespace Domain.Repositories;

public interface IOrderRepository
{
    public bool AddOrder(Order order);
    public bool UpdateOrder(Guid id, Order order);
    public bool DeleteOrder(Guid id);
    public Order GetOrderById(Guid id);
    public bool AddOrderItemToOrder(Guid id, OrderItem orderItem);
    public bool RemoveOrderItemFromOrder(Guid id, OrderItem orderItem);
}
