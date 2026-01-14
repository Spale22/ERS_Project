using Domain.Database;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IDatabase db;

    public OrderRepository(IDatabase database)
    {
        db = database;
    }

    public bool AddOrder(Order order)
    {
        if (order == null)
            return false;

        if (db.Tables.Orders.Any(o => o.Id == order.Id))
            return false;

        db.Tables.Orders.Add(order);
        return true;
    }

    public bool DeleteOrder(Guid orderId)
    {
        for (int i = 0; i < db.Tables.Orders.Count; i++)
        {
            if (db.Tables.Orders[i].Id == orderId)
                return db.Tables.Orders.Remove(db.Tables.Orders[i]);
        }

        return false;
    }

    public Order GetOrderById(Guid orderId)
    {
        return db.Tables.Orders.FirstOrDefault(o => o.Id == orderId) ?? new Order();
    }

    public bool UpdateOrder(Guid orderId, Order order)
    {
        if (order == null)
            return false;

        for (int i = 0; i < db.Tables.Orders.Count; i++)
        {
            if (db.Tables.Orders[i].Id == orderId)
            {
                db.Tables.Orders[i] = order;
                return true;
            }
        }

        return false;
    }

    public bool AddOrderItemToOrder(Guid orderId, OrderItem orderItem)
    {
        Order order = GetOrderById(orderId);

        if (order == null || order.Id == Guid.Empty)
            return false;

        order.OrderItems.Add(orderItem);

        return true;
    }

    public bool RemoveOrderItemFromOrder(Guid orderId, OrderItem orderItem)
    {
        Order order = GetOrderById(orderId);

        if (order == null || order.Id == Guid.Empty)
            return false;

        return order.OrderItems.Remove(orderItem);
    }

    public IEnumerable<Order> GetAllOrders()
    { 
        return db.Tables.Orders;
    }
}
