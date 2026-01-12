using Domain.Database;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;

public class SalesCatalogRepository : ISalesCatalogRepository
{
    private readonly IDatabase db;

    public SalesCatalogRepository(IDatabase database)
    {
        db = database;
    }

    public bool AddSalesCatalog(SalesCatalog salesCatalog)
    {
        if (salesCatalog == null)
            return false;

        if (db.Tables.SalesCatalogs.Any(sc => sc.CatalogId == salesCatalog.CatalogId))
            return false;

        db.Tables.SalesCatalogs.Add(salesCatalog);
        return true;
    }

    public bool DeleteSalesCatalog(Guid catalogId)
    {
        for (int i = 0; i < db.Tables.SalesCatalogs.Count; i++)
        {
            if (db.Tables.SalesCatalogs[i].CatalogId == catalogId)
                return db.Tables.SalesCatalogs.Remove(db.Tables.SalesCatalogs[i]);
        }

        return false;
    }

    public SalesCatalog GetSalesCatalogById(Guid catalogId)
    {
        return db.Tables.SalesCatalogs.FirstOrDefault(sc => sc.CatalogId == catalogId) ?? new SalesCatalog();
    }

    public bool UpdateSalesCatalog(Guid catalogId, SalesCatalog newSalesCatalog)
    {
        if (newSalesCatalog == null)
            return false;

        for (int i = 0; i < db.Tables.SalesCatalogs.Count; i++)
        {
            if (db.Tables.SalesCatalogs[i].CatalogId == catalogId)
            {
                db.Tables.SalesCatalogs[i] = newSalesCatalog;
                return true;
            }
        }

        return false;
    }

    public bool AddRobotToSalesCatalog(Guid catalogId, Robot robot)
    {
        SalesCatalog salesCatalog = GetSalesCatalogById(catalogId);

        if (salesCatalog == null || salesCatalog.CatalogId == Guid.Empty)
            return false;

        if (salesCatalog.Robots.Any(r => r.Id == robot.Id))
            return false;

        salesCatalog.Robots.Add(robot);

        return true;
    }

    public bool RemoveRobotFromSalesCatalog(Guid catalogId, Guid robotId)
    {
        SalesCatalog salesCatalog = GetSalesCatalogById(catalogId);

        if (salesCatalog == null || salesCatalog.CatalogId == Guid.Empty)
            return false;

        for (int i = 0; i < salesCatalog.Robots.Count; i++)
        {
            if (salesCatalog.Robots[i].Id == robotId)
            {
                salesCatalog.Robots.RemoveAt(i);
                return true;
            }
        }

        return false;
    }
}
