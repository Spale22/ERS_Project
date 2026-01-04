using Domain.Models;

namespace Domain.Database;

public class DatabaseTables
{
    public Dictionary<Guid, Robot> RobotsTable { get; set; } = new();
    public Dictionary<Guid, SalesCatalog> SalesCatalogsTable { get; set; } = new();
    public Dictionary<Guid, User> UsersTable { get; set; } = new();
    public Dictionary<Guid, LogisticCenter> LogisticCentersTable { get; set; } = new();
    public Dictionary<Guid, Container> ContainersTable { get; set; } = new();
    public Dictionary<Guid, Order> OrdersTable { get; set; } = new();
    public Dictionary<Guid, Component> ComponentsTable { get; set; } = new();
    public DatabaseTables() { }
}
