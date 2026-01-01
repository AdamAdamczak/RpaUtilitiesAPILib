namespace RpaUtilities.Http;

public interface IHttpClient
{
    Task<ApiResult<T>> GetAsync<T>(string url);
}