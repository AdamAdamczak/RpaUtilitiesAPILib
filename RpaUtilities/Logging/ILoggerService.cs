namespace RpaUtilities.Logging;

public interface ILoggerService
{
    void Info(string message);
    void Error(string message, Exception ex);
}
