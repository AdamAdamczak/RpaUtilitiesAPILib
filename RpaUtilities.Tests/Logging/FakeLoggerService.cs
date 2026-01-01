using RpaUtilities.Logging;

public class FakeLoggerService : ILoggerService
{
    public void Info(string message)
    {
        //  test
    }

    public void Error(string message, Exception ex)
    {
        //  test
    }
}
