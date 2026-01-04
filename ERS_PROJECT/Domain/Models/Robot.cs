using Domain.Enumerations;

namespace Domain.Models;

public class Robot
{
    public Guid Id { get; set; }
    public string Model { get; set; }
    public RobotPurpose Purpose { get; set; }
    public int PayloadCapacityKg { get; set; }
    public string SerialNumber { get; set; }
    public Guid KeyComponentId { get; set; }
    public DateTime FinalAssemblyDate { get; set; }

    public Robot()
    {
        Id = Guid.Empty;
        Model = string.Empty;
        Purpose = RobotPurpose.Unknown;
        PayloadCapacityKg = 0;
        SerialNumber = string.Empty;
        KeyComponentId = Guid.Empty;
        FinalAssemblyDate = DateTime.MinValue;
    }

    public Robot(Guid id, string model, RobotPurpose purpose, int payloadCapacityKg, Guid keyComponentId, DateTime finalAssemblyDate)
    {
        Id = id;
        Model = model;
        Purpose = purpose;
        PayloadCapacityKg = payloadCapacityKg;
        KeyComponentId = keyComponentId;
        FinalAssemblyDate = finalAssemblyDate;

        SerialNumber = $"RB-2025-{Id}";
    }
}
