using LogHub.Models;

namespace LogHub.Sinks;

public interface ISink
{
    void Write(LogEntry entry);
}

public class ConsoleSink : ISink
{
    public void Write(LogEntry entry)
    {
        Console.WriteLine($"[{entry.Timestamp:HH:mm:ss}] {entry.MetricName}: {entry.Value}");
    }
}

public class MemorySink : ISink
{
    public List<LogEntry> Entries { get; } = new();
    public void Write(LogEntry entry) => Entries.Add(entry);
}