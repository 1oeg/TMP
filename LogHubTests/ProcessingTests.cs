using Xunit;
using LogHub.Parsing;
using LogHub.Filtering;
using LogHub.Sinks;
using LogHub.Processing;

public class ProcessingTests
{
    [Fact]
    public void Parser_ValidLine_ReturnsEntry()
    {
        var parser = new PrometheusParser();
        var entry = parser.Parse("http_requests_total{method=\"GET\"} 150 1620000000");
        Assert.NotNull(entry);
        Assert.Equal("http_requests_total", entry.MetricName);
        Assert.Equal(150, entry.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("bad line")]
    [InlineData("metric{} not_a_number")]
    public void Parser_BadLines_ReturnsNull(string input)
    {
        var parser = new PrometheusParser();
        Assert.Null(parser.Parse(input));
    }

    [Fact]
    public void Filter_ValueBelowThreshold_ReturnsFalse()
    {
        var filter = new LogFilter(10);
        var entry = new LogHub.Models.LogEntry { Value = 5 };
        Assert.False(filter.ShouldInclude(entry));
    }

    [Fact]
    public void Service_ValidLine_WritesToMemorySink()
    {
        // Arrange (без работы с диском, только in-memory)
        var sink = new MemorySink();
        var service = new LogProcessingService(new PrometheusParser(), new LogFilter(0), sink);

        // Act
        service.ProcessLine("test_metric 42.5");

        // Assert
        Assert.Single(sink.Entries);
        Assert.Equal(42.5, sink.Entries[0].Value);
    }
}