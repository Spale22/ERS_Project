using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.ApplicationServices;

public class RobotAssemblyService : IRobotAssemblyService
{
    private readonly IRobotRepository robotRepository;
    private readonly IComponentRepository componentRepository;
    private readonly IComponentProductionService componentProductionService;
    private readonly ILoggerService logger;

    public RobotAssemblyService(IComponentRepository componentRepository, IRobotRepository robotRepository, IComponentProductionService componentProductionService, ILoggerService logger)
    {
        this.robotRepository = robotRepository;
        this.componentRepository = componentRepository;
        this.componentProductionService = componentProductionService;
        this.logger = logger;
    }


    public Robot StartAssembly(Robot robot)
    {
        throw new NotImplementedException();
    }
    public IEnumerable<Robot> GetAssembledRobots(Robot robot, int numberOfUnits)
    {
        List<Robot> assembledRobots = new List<Robot>();
        for (int i = 0; i < numberOfUnits; i++)
        {
            Robot newRobot = StartAssembly(robot);
            if (newRobot == null || newRobot.Id == Guid.Empty)
            {
                logger.Log(LogType.ERROR, "Robot assembly failed.");
                return new List<Robot>();
            }
            assembledRobots.Add(newRobot);
        }

        logger.Log(LogType.INFO, "Robot assembly was successful.");
        return assembledRobots;
    }
}
