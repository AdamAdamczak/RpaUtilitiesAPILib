namespace RpaUtilities.Http;

public class ApiResult<T>
{
    public bool Success { get; }
    public T? Data { get; }
    public string? Error { get; }

    private ApiResult(bool success, T? data, string? error)
    {
        Success = success;
        Data = data;
        Error = error;
    }

    public static ApiResult<T> Ok(T data) =>
        new(true, data, null);

    public static ApiResult<T> Fail(string error) =>
        new(false, default, error);
}
