using Domain.Database;
using Domain.Models;
using Domain.Repositories;


namespace Database.Repositories;

public class RobotRepository : IRobotRepository
{
    private readonly IDatabase db;

    public RobotRepository(IDatabase database)
    {
        db = database;
    }

    public bool AddRobot(Robot robot)
    {
        if (robot == null)
            return false;

        if (db.Tables.Robots.Any(r => r.Id == robot.Id))
            return false;

        db.Tables.Robots.Add(robot);
        return true;
    }

    public bool DeleteRobot(Guid robotId)
    {
        for (int i = 0; i < db.Tables.Robots.Count; i++)
        {
            if (db.Tables.Robots[i].Id == robotId)
                return db.Tables.Robots.Remove(db.Tables.Robots[i]);
        }

        return false;
    }

    public Robot GetRobotById(Guid robotId)
    {
        return db.Tables.Robots.FirstOrDefault(r => r.Id == robotId) ?? new Robot();
    }

    public bool UpdateRobot(Guid robotId, Robot newRobot)
    {
        if (newRobot == null)
            return false;

        for (int i = 0; i < db.Tables.Robots.Count; i++)
        {
            if (db.Tables.Robots[i].Id == robotId)
            {
                db.Tables.Robots[i] = newRobot;
                return true;
            }
        }

        return false;
    }
}
