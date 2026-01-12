using Domain.Models;

namespace Domain.Services;

public interface ICalibrationService
{
    public bool ToleranceCalibration(Component newComponent, double correctionFactor);
}
