namespace Domain.Models;

public class SalesCatalog
{
    public Guid CatalogId { get; set; } = Guid.Empty;
    public List<Robot> Robots { get; set; } = new();

    public SalesCatalog() { }
    public SalesCatalog(Guid catalogId, List<Robot> robots)
    {
        CatalogId = catalogId;
        Robots = robots;
    }

}
