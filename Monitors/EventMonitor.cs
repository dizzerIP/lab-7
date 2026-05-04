using EventMonitoringSystem.Models;

namespace EventMonitoringSystem.Monitors;

public class EventMonitor
{
    // Событие – реализация паттерна Наблюдатель на встроенных средствах C#
    public event MetricEventHandler? OnMetricExceeded;

    public void CheckMetric(string metricName, double value, double threshold)
    {
        Console.WriteLine($"[Monitor] Проверка {metricName}: {value:F2} vs {threshold:F2}");

        if (value > threshold)
        {
            var eventData = new MetricData(metricName, value, threshold, DateTime.Now);
            var args = new MetricEventArgs($"{metricName}_Exceeded", eventData);
            // Вызов события (уведомление всех подписчиков)
            OnMetricExceeded?.Invoke(args);
        }
    }
}