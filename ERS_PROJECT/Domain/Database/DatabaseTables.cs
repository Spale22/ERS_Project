using Domain.Models;

namespace Domain.Database;

public class DatabaseTables
{
    public List<Robot> Robots { get; set; } = new();
    public List<SalesCatalog> SalesCatalogs { get; set; } = new();
    public List<User> Users { get; set; } = new();
    public List<LogisticCenter> LogisticCenters { get; set; } = new();
    public List<Container> Containers { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
    public List<Component> Components { get; set; } = new();
    public DatabaseTables() { }
}
