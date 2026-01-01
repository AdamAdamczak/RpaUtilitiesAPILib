using RpaUtilities.Logging;

namespace RpaUtilities.Retry;

public class RetryPolicy : IRetryPolicy
{
    private readonly int _maxRetries;
    private readonly TimeSpan _delay;
    private readonly ILoggerService _logger;

    public RetryPolicy(
        int maxRetries,
        TimeSpan delay,
        ILoggerService logger)
    {
        _maxRetries = maxRetries;
        _delay = delay;
        _logger = logger;
    }

    public async Task ExecuteAsync(Func<Task> action)
    {
        for (int attempt = 1; attempt <= _maxRetries; attempt++)
        {
            try
            {   _logger.Info($"Retry attempt {attempt} started");
                await action();
                _logger.Info($"Retry succeeded on attempt {attempt}");
                return;
            }
            catch (Exception ex) when (attempt < _maxRetries)
            {
                _logger.Error(
                    $"Retry failed on attempt {attempt}. Waiting {_delay.TotalMilliseconds} ms",
                    ex);
                await Task.Delay(_delay);
            }
        }
    }
}
