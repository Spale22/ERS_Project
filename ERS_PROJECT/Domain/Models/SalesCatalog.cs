namespace Domain.Models;

public class SalesCatalog
{
    public Guid CatalogId { get; set; } = Guid.Empty;
    public List<Robot> Robots { get; set; } = new();

    public SalesCatalog() { }
    public SalesCatalog(List<Robot> robots)
    {
        CatalogId = Guid.NewGuid();
        Robots = robots;
    }

}
