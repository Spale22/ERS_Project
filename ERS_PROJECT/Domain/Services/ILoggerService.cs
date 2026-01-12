using Domain.Enumerations;

namespace Domain.Services;

public interface ILoggerService
{
    public bool Log(LogType type, string message);
}
