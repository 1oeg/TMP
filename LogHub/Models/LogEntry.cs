namespace LogHub.Models;

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Level { get; set; } = "";
    public string MetricName { get; set; } = "";
    public double Value { get; set; }
}