using EventMonitoringSystem.Strategies;

namespace EventMonitoringSystem.Observers;

public class EmailHandler : EventHandlerBase
{
    private readonly string _email;

    public EmailHandler(IFormatStrategy strategy, string email) : base(strategy)
    {
        _email = email;
    }

    protected override void SendMessage(string message)
    {
        // Имитация отправки email
        Console.WriteLine($"[EmailHandler] Имитация отправки на {_email}:");
        Console.WriteLine(message);
    }

    protected override void LogResult()
    {
        Console.WriteLine($"[EmailHandler] Уведомление отправлено на {_email}");
    }
}