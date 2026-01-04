namespace Domain.Database;

public interface IDataBase
{
    public DatabaseTables Tables { get; set; }
    public bool SaveChanges();
}
