using Domain.Enumerations;
using Domain.Services;
using System.Globalization;

namespace Services.LoggerServices;

public class FileLoggerService(string path = "log.txt") : ILoggerService
{
    private string _path = path;

    public bool Log(LogType type, string message)
    {
        try
        {
            using StreamWriter sw = new(_path, append: true);
            sw.Write($"[{DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)}]: " + $"[{type}] {message}\n");

            return true;
        }
        catch
        {
            return false;
        }
    }
}
