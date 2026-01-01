using FluentAssertions;
using RpaUtilities.Retry;

namespace RpaUtilities.Tests.Retry;

public class RetryPolicyTests
{
    [Fact]
    public async Task ExecuteAsync_WhenActionFailsThenSucceeds_ShouldRetryAndSucceed()
    {
        // Arrange
        int attempts = 0;
        var policy = new RetryPolicy(
            maxRetries: 3,
            delay: TimeSpan.Zero,
            logger: new FakeLoggerService());

        // Act
        await policy.ExecuteAsync(() =>
        {
            attempts++;

            if (attempts < 2)
                throw new Exception("Temporary error");

            return Task.CompletedTask;
        });

        // Assert
        attempts.Should().Be(2);
    }
    [Fact]
    public async Task ExecuteAsync_WhenActionAlwaysFails_ShouldThrowAfterMaxRetries()
    {
        // Arrange
        int attempts = 0;

        var policy = new RetryPolicy(
            maxRetries: 3,
            delay: TimeSpan.Zero,
            logger: new FakeLoggerService());

        // Act
        Func<Task> act = () => policy.ExecuteAsync(() =>
        {
            attempts++;
            throw new InvalidOperationException("Fail");
        });

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        attempts.Should().Be(3);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldRetryConfiguredNumberOfTimes()
    {
        // Arrange
        int attempts = 0;

        var logger = new FakeLoggerService();

        var policy = new RetryPolicy(
            maxRetries: 3,
            delay: TimeSpan.Zero,
            logger: logger);

        // Act
        Func<Task> act = async () =>
            await policy.ExecuteAsync(() =>
            {
                attempts++;
                throw new Exception("fail");
            });

        // Assert
        await act.Should().ThrowAsync<Exception>();
        attempts.Should().Be(3);
    }

}
