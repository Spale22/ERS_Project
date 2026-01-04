using Domain.Database;

namespace Database.Database;
public class InMemoryDatabase : IDataBase
{
    public DatabaseTables Tables { get ; set; }

    public InMemoryDatabase()
    {
        Tables = new();
    }
    public bool SaveChanges()
    {
        return true;
    }
}
