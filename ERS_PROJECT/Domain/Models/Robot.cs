using Domain.Enumerations;

namespace Domain.Models;

public class Robot
{
    public Guid Id { get; set; }
    public string Model { get; set; }
    public RobotPurpose Purpose { get; set; }
    public RobotSize Payload { get; set; }
    public string SerialNumber { get; set; }
    public Guid KeyComponentId { get; set; }
    public Guid SecondaryComponentId { get; set; }
    public DateTime FinalAssemblyDate { get; set; }
    public int Price { get; set; }

    public Robot()
    {
        Id = Guid.Empty;
        Model = string.Empty;
        Purpose = RobotPurpose.Unknown;
        Payload = RobotSize.Unknown;
        SerialNumber = string.Empty;
        KeyComponentId = Guid.Empty;
        SecondaryComponentId = Guid.Empty;
        FinalAssemblyDate = DateTime.MinValue;
        Price = 0;
    }

    public Robot(string model, int price, RobotPurpose purpose, RobotSize payload, Guid keyComponentId, Guid secondaryComponentId, DateTime finalAssemblyDate)
    {
        Id = Guid.NewGuid();
        Model = model;
        Purpose = purpose;
        Payload = payload;
        KeyComponentId = keyComponentId;
        SecondaryComponentId = secondaryComponentId;
        FinalAssemblyDate = finalAssemblyDate;
        Price = price;
        SerialNumber = $"RB-2025-{Id}";
    }
}
