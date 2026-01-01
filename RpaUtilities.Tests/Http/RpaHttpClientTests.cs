using FluentAssertions;
using RpaUtilities.Http;
using RpaUtilities.Retry;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace RpaUtilities.Tests.Http;

public class RpaHttpClientTests
{
    [Fact]
    public async Task GetAsync_WhenResponseIsOk_ShouldReturnSuccessResult()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler((_, __) =>
            Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        JsonSerializer.Serialize(new TestDto { Name = "Adam" }))
                }));

        var httpClient = new HttpClient(handler);
        var logger = new FakeLoggerService();
        var retryPolicy = new RetryPolicy(3, TimeSpan.Zero, logger);

        var client = new RpaHttpClient(httpClient, retryPolicy, logger);

        // Act
        var result = await client.GetAsync<TestDto>("https://test");

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Name.Should().Be("Adam");
    }

    [Fact]
    public async Task GetAsync_WhenServerFails_ShouldRetryAndReturnFail()
    {
        // Arrange
        int calls = 0;

        var handler = new FakeHttpMessageHandler((_, __) =>
        {
            calls++;
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.InternalServerError));
        });

        var httpClient = new HttpClient(handler);
        var logger = new FakeLoggerService();
        var retryPolicy = new RetryPolicy(3, TimeSpan.Zero, logger);

        var client = new RpaHttpClient(httpClient, retryPolicy, logger);

        // Act
        var result = await client.GetAsync<object>("https://test");

        // Assert
        result.Success.Should().BeFalse();
        calls.Should().Be(3);
    }

    [Fact]
    public async Task GetAsync_WhenCancelled_ShouldReturnFail()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(async (_, ct) =>
        {
            await Task.Delay(5000, ct);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        var httpClient = new HttpClient(handler);
        var logger = new FakeLoggerService();
        var retry = new RetryPolicy(
            maxRetries: 1,
            delay: TimeSpan.Zero,
            logger: logger);

        var client = new RpaHttpClient(
            httpClient,
            retry,
            logger);

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        var result = await client.GetAsync<object>(
            "https://test",
            cts.Token);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().Contain("cancel");
    }

    private class TestDto
    {
        public string Name { get; set; } = "";
    }
}
