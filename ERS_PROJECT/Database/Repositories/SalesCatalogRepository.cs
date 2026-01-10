using Domain.Database;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;

public class SalesCatalogRepository : ISalesCatalogRepository
{
    IDatabase db;
    public SalesCatalogRepository(IDatabase database)
    {
        db = database;
    }
    public bool AddSalesCatalog(SalesCatalog salesCatalog)
    {
        try
        {
            return db.Tables.SalesCatalogsTable.TryAdd(salesCatalog.CatalogId, salesCatalog);
        }
        catch
        {
            return false;
        }
    }
    public bool DeleteSalesCatalog(Guid id)
    {
        try
        {
            return db.Tables.SalesCatalogsTable.Remove(id);
        }
        catch
        {
            return false;
        }
    }
    public SalesCatalog GetSalesCatalogById(Guid id)
    {
        try
        {
            return db.Tables.SalesCatalogsTable.GetValueOrDefault(id) ?? new SalesCatalog();
        }
        catch
        {
            return new SalesCatalog();
        }
    }
    public bool UpdateSalesCatalog(Guid id, SalesCatalog newSalesCatalog)
    {
        try
        {
            if (!db.Tables.SalesCatalogsTable.ContainsKey(id))
                return false;
            db.Tables.SalesCatalogsTable[id] = newSalesCatalog;
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool AddRobotToSalesCatalog(Guid id, Robot robot)
    {
        SalesCatalog salesCatalog = GetSalesCatalogById(id);

        if (salesCatalog == null)
            return false;

        salesCatalog.Robots.Add(robot);

        return true;
    }

    public bool RemoveRobotFromSalesCatalog(Guid id, Robot robot)
    {
        SalesCatalog salesCatalog = GetSalesCatalogById(id);

        if (salesCatalog == null)
            return false;

        salesCatalog.Robots.Remove(robot);

        return true;
    }
}
