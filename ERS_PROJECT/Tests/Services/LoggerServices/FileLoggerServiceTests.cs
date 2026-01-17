using Domain.Enumerations;
using NUnit.Framework;
using Services.LoggerServices;

namespace Tests.Services.LoggerServices;

[TestFixture]
public class FileLoggerServiceTests
{
    private string _testFilePath;
    private FileLoggerService _fileLoggerService;

    public FileLoggerServiceTests()
    {
        _testFilePath = string.Empty;
        _fileLoggerService = new FileLoggerService();
    }

    [SetUp]
    public void Setup()
    {
        _testFilePath = Path.Combine(Path.GetTempPath(), $"test_log_{Guid.NewGuid()}.txt");
        _fileLoggerService = new FileLoggerService(_testFilePath);
    }

    [Test]
    [TestCase(LogType.INFO, "Information message")]
    [TestCase(LogType.WARNING, "Warning message")]
    [TestCase(LogType.ERROR, "Error message")]
    public void Log_ValidMessage_WritesToFileSuccessfully(LogType logType, string message)
    {
        var result = _fileLoggerService.Log(logType, message);
        var logContent = File.ReadAllText(_testFilePath);

        Assert.That(File.Exists(_testFilePath), Is.True);
        Assert.That(result, Is.True);
        Assert.That(logContent, Does.Contain($"[{logType}] {message}"));
    }

    [Test]
    public void Log_MultipleMessages_AppendsToFile()
    {
        var messages = new[]
        {
            (LogType.INFO, "First message"),
            (LogType.WARNING, "Second message"),
            (LogType.ERROR, "Third message")
        };

        foreach (var (logType, message) in messages)
        {
            var result = _fileLoggerService.Log(logType, message);
            Assert.That(result, Is.True);
        }

        var logContent = File.ReadAllText(_testFilePath);
        foreach (var (logType, message) in messages)
        {
            Assert.That(logContent, Does.Contain($"[{logType}] {message}"));
        }

        var lines = logContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.That(lines.Length, Is.EqualTo(messages.Length));
    }

    [Test]
    public void Log_IncludesTimestamp()
    {
        var beforeLog = DateTime.Now;
        var result = _fileLoggerService.Log(LogType.INFO, "Test message");
        var logContent = File.ReadAllText(_testFilePath);

        Assert.That(result, Is.True);
        Assert.That(logContent, Does.Match(@"\[\d{2}\.\d{2}\.\d{4} \d{2}:\d{2}\]"));
    }

    [Test]
    public void Log_EmptyMessage_LogsSuccessfully()
    {
        var result = _fileLoggerService.Log(LogType.INFO, "");
        var logContent = File.ReadAllText(_testFilePath);

        Assert.That(result, Is.True);
        Assert.That(logContent, Does.Contain("[INFO] "));
    }

    [Test]
    public void Log_NullMessage_LogsSuccessfully()
    {
        var result = _fileLoggerService.Log(LogType.INFO, null);
        var logContent = File.ReadAllText(_testFilePath);

        Assert.That(result, Is.True);
        Assert.That(logContent, Does.Contain("[INFO]"));
    }

    [Test]
    public void Log_InvalidFilePath_ReturnsFalse()
    {
        var invalidPath = "Z:\\NonExistentDrive\\InvalidPath\\log.txt";
        var loggerWithInvalidPath = new FileLoggerService(invalidPath);
        var result = loggerWithInvalidPath.Log(LogType.INFO, "Test message");

        Assert.That(result, Is.False);
    }

    [Test]
    public void Constructor_DefaultPath_UsesDefaultLogFile()
    {
        var defaultLogger = new FileLoggerService();
        var result = defaultLogger.Log(LogType.INFO, "Default path test");

        Assert.That(result, Is.True);
        Assert.That(File.Exists("log.txt"), Is.True);

        if (File.Exists("log.txt"))
            File.Delete("log.txt");
    }

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_testFilePath))
            File.Delete(_testFilePath);

        _fileLoggerService = null;
    }
}