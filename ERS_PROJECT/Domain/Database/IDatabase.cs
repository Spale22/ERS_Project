namespace Domain.Database;

public interface IDatabase
{
    public DatabaseTables Tables { get; set; }
    public bool SaveChanges();
}
