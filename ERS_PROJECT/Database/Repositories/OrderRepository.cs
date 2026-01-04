using Domain.Database;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;

public class OrderRepository : IOrderRepository
{
    IDataBase database;
    public OrderRepository(IDataBase _database)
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
        catch (Exception ex) 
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
        catch (Exception ex)
        {
            return false;
        }
    }

    public Order GetOrderById(Guid id)
    {
        try
        {
            return database.Tables.OrdersTable.GetValueOrDefault(id);
        }
        catch (Exception ex)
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
        catch (Exception ex)
        {
            return false;
        }
    }
}
