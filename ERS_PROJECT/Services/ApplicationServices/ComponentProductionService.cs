using Domain.Services;
using Domain.Repositories;
using Domain.Enumerations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ApplicationServices;

public class ComponentProductionService : IComponentProductionService
{
    private readonly IComponentRepository componentRepository;
    ILoggerService logger;

    public ComponentProductionService(IComponentRepository _componentRepository, ILoggerService _logger)
    {
        componentRepository = _componentRepository;
        logger = _logger;
    }
    public bool CalibratePrecision(Component component, double percentage)
    {
        throw new NotImplementedException();
    }
    public bool OrderComponent(Component component)
    {
        throw new NotImplementedException();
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

        if(markedComponents == number)
        {
            logger.Log(LogType.INFO, $"Marked {number} components of type <{componentName}> as tested was successful");
            return true; 
        }
        else
        {
            logger.Log(LogType.ERROR, $"Marking components of type <{componentName}> as tested was unsuccessful");
            return false;
        }
    }
}
