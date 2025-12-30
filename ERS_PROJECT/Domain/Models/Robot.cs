using System;
using Domain.Enumerations;

namespace Domain.Models
{
    public class Robot
    {
        public Guid Id { get; }
        public string Model { get; }
        public RobotPurpose Purpose { get; set; }
        public int PayloadCapacityKg { get; }
        public string SerialNumber { get; }
        public Guid KeyComponentId { get; }
        public DateTime FinalAssemblyDate { get; }

        public Robot()
        {
            Id = Guid.Empty;
            Model = string.Empty;
            Purpose = default;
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
}
