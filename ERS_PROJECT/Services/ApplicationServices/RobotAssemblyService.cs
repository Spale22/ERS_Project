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

    private Component CheckComponentSupplies(Component component)
    {
        IEnumerable<Component> components = componentRepository.GetComponentsByName(component.Name);
        Component newComponent = components.FirstOrDefault(c => c.CStatus == ComponentStatus.Tested && c.Id != component.Id) ?? new Component();
        if (newComponent.Id != Guid.Empty)
        {
            return newComponent;
        }

        return new Component();
    }

    public Robot StartAssembly(Robot robot)
    {
        Component keyComponent = componentRepository.GetComponentById(robot.KeyComponentId);
        Component secondaryComponent = componentRepository.GetComponentById(robot.SecondaryComponentId);

        if (keyComponent == null || keyComponent.Id == Guid.Empty)
        {
            logger.Log(LogType.ERROR, "Key component undefined");
            return new Robot();
        }
        if (secondaryComponent == null || secondaryComponent.Id == Guid.Empty)
        {
            logger.Log(LogType.ERROR, "Secondary component undefined");
            return new Robot();
        }

        Component newKeyComponent = CheckComponentSupplies(keyComponent);
        Component newSecondaryComponent = CheckComponentSupplies(secondaryComponent);

        if (newKeyComponent.Id == Guid.Empty)
        {
            newKeyComponent = componentProductionService.ManufactureComponent(keyComponent.Name, keyComponent.ManufactureMaterial, keyComponent.ManufactureMaterial);
            if (newKeyComponent == null || newKeyComponent.Id == Guid.Empty)
            {
                logger.Log(LogType.ERROR, "Manufacturing needed components was unsuccessful");
                return new Robot();
            }
            if (newKeyComponent.CStatus != ComponentStatus.Tested)
                componentProductionService.CalibratePrecision(newKeyComponent);
        }

        if (newSecondaryComponent.Id == Guid.Empty)
        {
            newSecondaryComponent = componentProductionService.ManufactureComponent(secondaryComponent.Name, secondaryComponent.ManufactureMaterial, secondaryComponent.ManufactureMaterial);
            if (newSecondaryComponent == null || newSecondaryComponent.Id == Guid.Empty)
            {
                logger.Log(LogType.ERROR, "Manufacturing needed components was unsuccessful");
                return new Robot();
            }
            if (newSecondaryComponent.CStatus != ComponentStatus.Tested)
                componentProductionService.CalibratePrecision(newSecondaryComponent);
        }

        Robot newRobot = new Robot(robot.Model, robot.Price, robot.Purpose, robot.Payload, newKeyComponent.Id, newSecondaryComponent.Id, robot.FinalAssemblyDate);

        newKeyComponent.CStatus = ComponentStatus.Installed;
        newSecondaryComponent.CStatus = ComponentStatus.Installed;

        if (!componentRepository.UpdateComponent(newKeyComponent.Id, newKeyComponent))
        {
            logger.Log(LogType.ERROR, "Updating key component in repository was unsuccessful");
            return new Robot();
        }

        if (!componentRepository.UpdateComponent(newSecondaryComponent.Id, newSecondaryComponent))
        {
            logger.Log(LogType.ERROR, "Updating secondary component in repository was unsuccessful");
            return new Robot();
        }

        if (!robotRepository.AddRobot(newRobot))
        {
            logger.Log(LogType.ERROR, "Adding robot to repository was unsuccessful");
            return new Robot();
        }

        return newRobot;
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
