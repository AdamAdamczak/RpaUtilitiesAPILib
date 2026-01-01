using FluentAssertions;
using RpaUtilities.Validation;
using System;

namespace RpaUtilities.Tests.Validation;

public class GuardTests
{
    [Fact]
    public void AgainstNull_WhenValueIsNull_ShouldThrowArgumentNullException()
    {
        // Arrange
        object? value = null;

        // Act
        Action act = () => Guard.AgainstNull(value, "value");

        // Assert
        act.Should().Throw<ArgumentNullException>()
           .WithParameterName("value");
    }

    [Fact]
    public void AgainstNull_WhenValueIsNotNull_ShouldNotThrow()
    {
        // Arrange
        var value = new object();

        // Act
        Action act = () => Guard.AgainstNull(value, "value");

        // Assert
        act.Should().NotThrow();
    }

    [Fact]
    public void AgainstEmpty_WhenStringIsEmpty_ShouldThrowArgumentException()
    {
        // Arrange
        string? value = "";

        // Act
        Action act = () => Guard.AgainstEmpty(value, "value");

        // Assert
        act.Should().Throw<ArgumentException>()
           .WithParameterName("value");
    }

    [Fact]
    public void AgainstEmpty_WhenStringIsValid_ShouldNotThrow()
    {
        // Arrange
        string value = "ok";

        // Act
        Action act = () => Guard.AgainstEmpty(value, "value");

        // Assert
        act.Should().NotThrow();
    }
}
