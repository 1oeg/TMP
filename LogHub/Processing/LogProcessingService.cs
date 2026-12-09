using LogHub.Models;
using LogHub.Parsing;
using LogHub.Filtering;
using LogHub.Sinks;

namespace LogHub.Processing;

public class LogProcessingService
{
    private readonly ILogParser _parser;
    private readonly LogFilter _filter;
    private readonly ISink _sink;

    // Внедрение зависимостей (DIP)
    public LogProcessingService(ILogParser parser, LogFilter filter, ISink sink)
    {
        _parser = parser;
        _filter = filter;
        _sink = sink;
    }

    public void ProcessLine(string rawLine)
    {
        var entry = _parser.Parse(rawLine);
        if (entry == null) return; // Плохая строка
        if (_filter.ShouldInclude(entry))
        {
            _sink.Write(entry);
        }
    }
}