using Domain.Models;

namespace Domain.Repositories;

public interface IRobotRepository
{
    public bool AddRobot(Robot robot);
    public bool UpdateRobot(Guid robotId, Robot robot);
    public bool DeleteRobot(Guid robotId);
    public Robot GetRobotById(Guid robotId);
}
