using Database.Database;
using Domain.Database;

namespace Application;

public class Program
{
    public static void Main(string[] args)
    {
        IDatabase database = new InMemoryDatabase();

    }
}