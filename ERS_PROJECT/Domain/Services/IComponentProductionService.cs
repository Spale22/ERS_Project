using System.ComponentModel;

namespace Domain.Services;

public interface IComponentProductionService
{
    public bool OrderComponent(Component component);
    public bool CalibratePrecision(Component component, double percentage);
    public bool MarkComponentAsTested(string componentName, int number);
}
