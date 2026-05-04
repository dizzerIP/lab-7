using EventMonitoringSystem.Models;
using EventMonitoringSystem.Strategies;

namespace EventMonitoringSystem.Observers;

public abstract class EventHandlerBase
{
    protected IFormatStrategy _formatStrategy;

    protected EventHandlerBase(IFormatStrategy strategy)
    {
        _formatStrategy = strategy;
    }

    // Метод для динамической смены стратегии форматирования
    public void SetStrategy(IFormatStrategy strategy)
    {
        _formatStrategy = strategy;
    }

    public void ProcessEvent(MetricEventArgs e)
    {
        // Шаг 1: форматирование сообщения с помощью выбранной стратегии
        string formattedMessage = FormatMessage(e.EventType, e.Data);

        // Шаг 2: отправка уведомления (реализуется в подклассах)
        SendMessage(formattedMessage);

        // Шаг 3: логирование результата (опционально, можно переопределить)
        LogResult();
    }

    // Метод, использующий стратегию. Может быть переопределён, но обычно достаточно базовой реализации.
    protected virtual string FormatMessage(string eventType, MetricData data)
    {
        return _formatStrategy.Format(eventType, data);
    }

    // Абстрактные шаги, которые будут реализованы конкретными обработчиками
    protected abstract void SendMessage(string message);

    // Hook-метод – имеет пустую реализацию, подклассы могут переопределить
    protected virtual void LogResult()
    {
        // По умолчанию ничего не делаем
    }
}