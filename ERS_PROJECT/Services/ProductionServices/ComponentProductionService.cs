using Domain.Constants;
using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.ProductionServices;

public class ComponentProductionService : IComponentProductionService
{
    private readonly IComponentRepository componentRepository;
    private readonly ILoggerService logger;

    public ComponentProductionService(IComponentRepository _componentRepository, ILoggerService _logger)
    {
        componentRepository = _componentRepository;
        logger = _logger;
    }
    public bool CalibratePrecision(Component component)
    {
        if (component.PrecisionLevel > OptimalComponentTolerance.Tolerance)
        {
            component.PrecisionLevel -= component.PrecisionLevel - OptimalComponentTolerance.Tolerance;
        }
        return MarkComponentAsTested(component.Name, 1);
    }

    public Component ManufactureComponent(string componentName, string componentManufactureMaterial, string componentManufactureCountry)
    {
        double plevel = Random.Shared.NextDouble() * (0.1 - 0.001) + 0.001;

        Component newComponent = new Component(
            componentName,
            plevel,
            componentManufactureMaterial,
            componentManufactureCountry,
            ComponentStatus.Produced
        );

        if (!componentRepository.AddComponent(newComponent))
        {
            logger.Log(LogType.ERROR, $"[ComponentProductionService] Adding component <{componentName}> to repository was unsuccessful");
            return new Component();
        }

        logger.Log(LogType.INFO, $"[ComponentProductionService] Manufacturing component <{componentName}> was successful");

        return newComponent;
    }
    public bool MarkComponentAsTested(string componentName, int number)
    {
        var matchingComponents = componentRepository.GetComponentsByName(componentName).Where(c => c.CStatus == ComponentStatus.Produced);

        int markedComponents = 0;
        foreach (var matchingComponent in matchingComponents)
        {
            matchingComponent.CStatus = ComponentStatus.Tested;
            componentRepository.UpdateComponent(matchingComponent.Id, matchingComponent);
            markedComponents++;
            if (markedComponents == number)
                break;
        }

        if (markedComponents == number)
        {
            logger.Log(LogType.INFO, $"[ComponentProductionService] Marking {number} components of type <{componentName}> as tested was successful");
            return true;
        }
        else
        {
            logger.Log(LogType.ERROR, $"[ComponentProductionService] Marking components of type <{componentName}> as tested was unsuccessful");
            return false;
        }
    }
}
