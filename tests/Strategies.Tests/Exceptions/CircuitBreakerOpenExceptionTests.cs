// <copyright file="CircuitBreakerOpenExceptionTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Tests.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions;

public class CircuitBreakerOpenExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_ShouldSetMessageProperty()
    {
        // Arrange
        const string message = "Circuit breaker is open";

        // Act
        var exception = new CircuitBreakerOpenException(message);

        // Assert
        exception.ShouldSatisfyAllConditions(
            x => x.Message.ShouldBe(message),
            x => x.InnerException.ShouldBeNull());
    }

    [Fact]
    public void Constructor_WithMessageAndInnerException_ShouldSetProperties()
    {
        // Arrange
        const string message = "Circuit breaker is open with inner";
        var innerException = new InvalidOperationException("Inner error");

        // Act
        var exception = new CircuitBreakerOpenException(message, innerException);

        // Assert
        exception.ShouldSatisfyAllConditions(
            x => x.Message.ShouldBe(message),
            x => x.InnerException.ShouldBeSameAs(innerException));
    }
}
