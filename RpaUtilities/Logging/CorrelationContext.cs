namespace RpaUtilities.Logging;

public static class CorrelationContext
{
    private static readonly AsyncLocal<string?> _correlationId = new();

    public static string CorrelationId
    {
        get => _correlationId.Value ??= Guid.NewGuid().ToString();
        set => _correlationId.Value = value;
    }
}
