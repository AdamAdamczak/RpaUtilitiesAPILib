using Microsoft.Extensions.DependencyInjection;
using RpaUtilities.DependencyInjection;
using RpaUtilities.Retry;

var services = new ServiceCollection();
services.AddRpaUtilities();

var provider = services.BuildServiceProvider();

var retry = provider.GetRequiredService<IRetryPolicy>();

int attempts = 0;

try
{
    await retry.ExecuteAsync(() =>
    {
        attempts++;
        Console.WriteLine($"Action attempt {attempts}");

        if (attempts < 7)
            throw new Exception("Simulated failure");

        return Task.CompletedTask;
    });
}
catch
{
    Console.WriteLine("Final failure");
}
