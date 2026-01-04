using Domain.Models;

namespace Domain.Repositories;

public interface IRobotRepository
{
    public bool AddRobot(Robot robot);
    public bool UpdateRobot(Guid id, Robot robot);
    public bool DeleteRobot(Guid id);
    public Component GetRobotById(Guid id);
}
