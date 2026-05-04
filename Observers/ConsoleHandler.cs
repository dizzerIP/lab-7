using EventMonitoringSystem.Strategies;

namespace EventMonitoringSystem.Observers;

public class ConsoleHandler : EventHandlerBase
{
    public ConsoleHandler(IFormatStrategy strategy) : base(strategy) { }

    protected override void SendMessage(string message)
    {
        // Имитация отправки в консоль
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[ConsoleHandler] {message}");
        Console.ResetColor();
    }

    protected override void LogResult()
    {
        Console.WriteLine("[ConsoleHandler] Уведомление отправлено в консоль.");
    }
}