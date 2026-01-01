using Serilog;
using RpaUtilities.Logging;
using Microsoft.Extensions.DependencyInjection;
using RpaUtilities.Http;
using RpaUtilities.Retry;

namespace RpaUtilities.DependencyInjection;
using Microsoft.Extensions.Configuration;
using RpaUtilities.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRpaUtilities(
        this IServiceCollection services)
    {
        // CONFIG
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var retryOptions = configuration
            .GetSection("Retry")
            .Get<RetryOptions>()
            ?? throw new InvalidOperationException("Retry configuration missing");

        // LOGGER
        var logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .CreateLogger();

        services.AddSingleton<Serilog.ILogger>(logger);
        services.AddSingleton<ILoggerService, SerilogLoggerService>();

        // Retry
        services.AddSingleton<IRetryPolicy>(sp =>
            new RetryPolicy(
                maxRetries: retryOptions.MaxRetries,
                delay: TimeSpan.FromMilliseconds(retryOptions.DelayMilliseconds),
                logger: sp.GetRequiredService<ILoggerService>()));

        // Http
        services.AddSingleton<HttpClient>();
        services.AddSingleton<IHttpClient, RpaHttpClient>();

        return services;
    }
}
