using LogHub.Models;

namespace LogHub.Filtering;

public class LogFilter
{
    private readonly double _threshold;
    public LogFilter(double threshold) => _threshold = threshold;

    public bool ShouldInclude(LogEntry entry) => entry.Value >= _threshold;
}