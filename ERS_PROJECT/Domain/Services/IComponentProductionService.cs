using Domain.Models;

namespace Domain.Services;

public interface IComponentProductionService
{
    public Component ManufactureComponent(string componentName, string componentManufactureMaterial, string componentManufactureCountry);
    public bool CalibratePrecision(Component component);
    public bool MarkComponentAsTested(string componentName, int number);
}
