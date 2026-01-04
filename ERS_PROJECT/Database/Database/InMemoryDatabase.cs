using Domain.Database;

namespace Database.Database;
public class InMemoryDatabase : IDatabase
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
