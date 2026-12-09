using LogHub.Models;

namespace LogHub.Parsing;

public interface ILogParser
{
    LogEntry? Parse(string rawLine);
}

public class PrometheusParser : ILogParser
{
    public LogEntry? Parse(string rawLine)
    {
        // Упрощенный разбор формата Prometheus
        try
        {
            var parts = rawLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) return null;

            var metricName = parts[0].Split('{')[0]; // отсекаем лейблы
            if (!double.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture, out var val))
                return null;

            return new LogEntry
            {
                Timestamp = DateTime.UtcNow,
                Level = "INFO",
                MetricName = metricName,
                Value = val
            };
        }
        catch
        {
            return null; // "Плохая" строка
        }
    }
}