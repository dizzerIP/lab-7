using EventMonitoringSystem.Strategies;

namespace EventMonitoringSystem.Observers;

public class FileHandler : EventHandlerBase
{
    private readonly string _filePath;

    public FileHandler(IFormatStrategy strategy, string filePath = "notifications.log")
        : base(strategy)
    {
        _filePath = filePath;
    }

    protected override void SendMessage(string message)
    {
        // Имитация асинхронной записи в файл (синхронно для простоты)
        File.AppendAllText(_filePath, message + Environment.NewLine);
    }

    protected override void LogResult()
    {
        Console.WriteLine($"[FileHandler] Сообщение записано в файл {_filePath}");
    }
}