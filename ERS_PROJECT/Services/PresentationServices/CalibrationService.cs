using Domain.Services;
using Domain.Models;

namespace Services.PresentationServices;

public class CalibrationService : ICalibrationService
{
    public bool ToleranceCalibration(Component newComponent, double correctionFactor)
    {
        if (newComponent == null)
            return false;

        newComponent.PrecisionLevel -= correctionFactor;
        if (newComponent.PrecisionLevel < 0)
            newComponent.PrecisionLevel = 0;

        return true;
    }
}
