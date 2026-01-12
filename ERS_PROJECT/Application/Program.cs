using Database.Database;
using Database.Repositories;
using Domain.Database;
using Domain.Repositories;

namespace Application;

public class Program
{
    public static void Main(string[] args)
    {
        IDatabase database = new InMemoryDatabase();
        IRobotRepository robotRepository = new RobotRepository(database);
        IComponentRepository componentRepository = new ComponentRepository(database);
        ILogisticCenterRepository logisticCenterRepository = new LogisticCenterRepository(database);
        DatabaseSeeder.Seed(robotRepository, componentRepository, logisticCenterRepository);
    }
}