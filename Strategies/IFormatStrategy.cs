using EventMonitoringSystem.Models;

namespace EventMonitoringSystem.Strategies;

public interface IFormatStrategy
{
    string Format(string eventType, MetricData data);
}

public class TextFormatStrategy : IFormatStrategy
{
    public string Format(string eventType, MetricData data) =>
        $"[{data.Timestamp:yyyy-MM-dd HH:mm:ss}] {eventType}: {data.MetricName} = {data.Value:F2} (порог {data.Threshold:F2})";
}

public class JsonFormatStrategy : IFormatStrategy
{
    public string Format(string eventType, MetricData data) =>
        $$"""
        {
          "timestamp": "{{data.Timestamp:O}}",
          "event": "{{eventType}}",
          "metric": "{{data.MetricName}}",
          "value": {{data.Value}},
          "threshold": {{data.Threshold}}
        }
        """;
}

public class HtmlFormatStrategy : IFormatStrategy
{
    public string Format(string eventType, MetricData data) =>
        $"""
        <div class='alert'>
          <strong>{data.Timestamp:yyyy-MM-dd HH:mm:ss}</strong><br/>
          <span style='color:red'>{eventType}</span><br/>
          Метрика: {data.MetricName} = {data.Value:F2} (порог {data.Threshold:F2})
        </div>
        """;
}