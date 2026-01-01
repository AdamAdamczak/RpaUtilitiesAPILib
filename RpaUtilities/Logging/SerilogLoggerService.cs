using Serilog;

namespace RpaUtilities.Logging;

public class SerilogLoggerService : ILoggerService
{
    private readonly ILogger _logger;

    public SerilogLoggerService(ILogger logger)
    {
        _logger = logger;
    }

    public void Info(string message)
    {
        _logger.ForContext("CorrelationId", CorrelationContext.CorrelationId).Information(message);
    }

    public void Error(string message, Exception ex)
    {
        _logger.ForContext("CorrelationId", CorrelationContext.CorrelationId).Error(ex, message);
    }
}
