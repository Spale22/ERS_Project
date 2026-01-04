using Domain.Models;
using Domain.Database;
using Domain.Repositories;

namespace Database.Repositories;

public class SalesCatalogRepository : ISalesCatalogRepository
{
    IDataBase db;
    public SalesCatalogRepository(IDataBase database)
    {
        db = database;
    }
    public bool AddSalesCatalog(SalesCatalog salesCatalog)
    {
        try
        {
            return db.Tables.SalesCatalogsTable.TryAdd(salesCatalog.CatalogId, salesCatalog);
        }
        catch (Exception ex)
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
        catch (Exception ex)
        {
            return false;
        }
    }
    public SalesCatalog GetSalesCatalogById(Guid id)
    {
        try
        {
            return db.Tables.SalesCatalogsTable.GetValueOrDefault(id);
        }
        catch (Exception ex)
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
        catch (Exception ex)
        {
            return false;
        }
    }
}
