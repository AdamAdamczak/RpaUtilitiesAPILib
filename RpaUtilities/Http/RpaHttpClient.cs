using System.Net.Http.Json;
using RpaUtilities.Logging;
using RpaUtilities.Retry;

namespace RpaUtilities.Http;

public class RpaHttpClient : IHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly IRetryPolicy _retryPolicy;
    private readonly ILoggerService _logger;
    public RpaHttpClient(
        HttpClient httpClient,
        IRetryPolicy retryPolicy,
        ILoggerService logger)
    {
        _httpClient = httpClient;
        _retryPolicy = retryPolicy;
        _logger = logger;

        _httpClient.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<ApiResult<T>> GetAsync<T>(string url, CancellationToken cancellationToken = default)
    {
        try
        {
            T? result = default;

            await _retryPolicy.ExecuteAsync(async () =>
            {
                _logger.Info($"GET {url} started");

                var response = await _httpClient.GetAsync(
                    url,
                    cancellationToken);
                
                response.EnsureSuccessStatusCode();

                result = await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            });

            return ApiResult<T>.Ok(result!);
        }
        catch (OperationCanceledException)
        {
            _logger.Error("HTTP request cancelled or timed out", new TaskCanceledException());
            return ApiResult<T>.Fail("Request cancelled or timed out");
        }
        catch (Exception ex)
        {
            _logger.Error("HTTP request failed", ex);
            return ApiResult<T>.Fail(ex.Message);
        }
    }
}
