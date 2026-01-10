using Domain.Database;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;

public class OrderRepository : IOrderRepository
{
    IDatabase database;
    public OrderRepository(IDatabase _database)
    {
        database = _database;

    }
    public bool AddOrder(Order order)
    {
        try
        {
            database.Tables.OrdersTable.TryAdd(order.Id, order);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool DeleteOrder(Guid id)
    {
        try
        {
            return database.Tables.OrdersTable.Remove(id);
        }
        catch
        {
            return false;
        }
    }

    public Order GetOrderById(Guid id)
    {
        try
        {
            return database.Tables.OrdersTable.GetValueOrDefault(id) ?? new Order();
        }
        catch
        {
            return new Order();
        }
    }

    public bool UpdateOrder(Guid id, Order order)
    {
        try
        {
            if (!database.Tables.OrdersTable.ContainsKey(id))
                return false;

            database.Tables.OrdersTable[id] = order;
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool AddOrderItemToOrder(Guid id, OrderItem orderItem)
    {
        Order order = GetOrderById(id);

        if (order == null)
            return false;

        order.OrderItems.Add(orderItem);

        return true;
    }

    public bool RemoveOrderItemFromOrder(Guid id, OrderItem orderItem)
    {
        Order order = GetOrderById(id);

        if (order == null)
            return false;

        order.OrderItems.Add(orderItem);

        return true;
    }
}
