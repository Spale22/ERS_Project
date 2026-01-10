using Domain.Database;
using Domain.Models;
using Domain.Repositories;


namespace Database.Repositories;

public class RobotRepository : IRobotRepository
{
    IDatabase database;

    public RobotRepository(IDatabase _database)
    {
        database = _database;
    }
    public bool AddRobot(Robot robot)
    {
        try
        {
            database.Tables.RobotsTable.TryAdd(robot.Id, robot);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool DeleteRobot(Guid id)
    {
        try
        {
            return database.Tables.RobotsTable.Remove(id);
        }
        catch
        {
            return false;
        }
    }

    public Robot GetRobotById(Guid id)
    {
        try
        {
            return database.Tables.RobotsTable.GetValueOrDefault(id) ?? new Robot();
        }
        catch
        {
            return new Robot();
        }
    }

    public bool UpdateRobot(Guid id, Robot robot)
    {
        try
        {
            if (!database.Tables.RobotsTable.ContainsKey(id))
                return false;

            database.Tables.RobotsTable[id] = robot;
            return true;
        }
        catch
        {
            return false;
        }
    }
}
