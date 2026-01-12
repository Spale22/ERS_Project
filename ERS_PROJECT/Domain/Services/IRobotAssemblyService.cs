using Domain.Models;

namespace Domain.Services;

public interface IRobotAssemblyService
{
    public Robot StartAssembly(Robot robot);
    public IEnumerable<Robot> GetAssembledRobots(Robot robot, int numberOfUnits);
}
