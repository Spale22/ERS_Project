using Domain.Enumerations;

namespace Domain.Models;

public class Component
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public double PrecisionLevel { get; set; }
    public string ManufactureMaterial { get; set; }
    public string ManufactureCountry { get; set; }
    public ComponentStatus CStatus { get; set; }


    public Component()
    {
        Id = Guid.Empty;
        Name = string.Empty;
        PrecisionLevel = 0;
        ManufactureMaterial = string.Empty;
        ManufactureCountry = string.Empty;
        CStatus = ComponentStatus.Unknown;
    }

    public Component(string name, double plevel, string mmaterial, string mcountry, ComponentStatus cstatus)
    {
        Id = Guid.NewGuid();
        Name = name;
        PrecisionLevel = plevel;
        ManufactureMaterial = mmaterial;
        ManufactureCountry = mcountry;
        CStatus = cstatus;
    }
}
