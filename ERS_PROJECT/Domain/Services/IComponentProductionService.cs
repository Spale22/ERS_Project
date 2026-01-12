using Domain.Models;

namespace Domain.Services;

public interface IComponentProductionService
{
    public Component ManufactureComponent(string componentName, string componentManufactureMaterial, string componentManufactureCountry);
    public bool CalibratePrecision(Component component, double percentage);
    public bool MarkComponentAsTested(string componentName, int number);
}
