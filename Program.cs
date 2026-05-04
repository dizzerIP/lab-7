using EventMonitoringSystem.Monitors;
using EventMonitoringSystem.Observers;
using EventMonitoringSystem.Strategies;

namespace EventMonitoringSystem;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Система мониторинга и оповещения ===\n");

        // 1. Создаём издателя (Subject)
        var monitor = new EventMonitor();

        // 2. Создаём обработчики (наблюдатели) с разными стратегиями форматирования
        var consoleHandlerText = new ConsoleHandler(new TextFormatStrategy());
        var consoleHandlerJson = new ConsoleHandler(new JsonFormatStrategy());
        var fileHandlerHtml = new FileHandler(new HtmlFormatStrategy(), "alerts.html");

        // Дополнительный email-обработчик (демонстрация расширяемости)
        var emailHandler = new EmailHandler(new TextFormatStrategy(), "admin@example.com");

        // 3. Подписываем обработчики на событие (паттерн Наблюдатель)
        monitor.OnMetricExceeded += consoleHandlerText.ProcessEvent;
        monitor.OnMetricExceeded += consoleHandlerJson.ProcessEvent;
        monitor.OnMetricExceeded += fileHandlerHtml.ProcessEvent;
        monitor.OnMetricExceeded += emailHandler.ProcessEvent;

        // 4. Имитация потока метрик (загрузка CPU, память, сеть)
        var metrics = new Dictionary<string, (double value, double threshold)>
        {
            ["CPU_Load"] = (45, 80),      // норма
            ["Memory_Usage"] = (85, 75),  // превышение
            ["Network_Activity"] = (120, 100) // превышение
        };

        Console.WriteLine("Начинаем проверку метрик...\n");

        foreach (var metric in metrics)
        {
            monitor.CheckMetric(metric.Key, metric.Value.value, metric.Value.threshold);
            Console.WriteLine(); // разделитель
        }

        // 5. Демонстрация динамической смены стратегии у существующего обработчика
        Console.WriteLine("\n--- Смена стратегии у ConsoleHandler (Text -> HTML) ---");
        consoleHandlerText.SetStrategy(new HtmlFormatStrategy());

        // Генерируем ещё одно событие
        monitor.CheckMetric("CPU_Load", 95, 80);

        Console.WriteLine("\nРабота завершена. Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}