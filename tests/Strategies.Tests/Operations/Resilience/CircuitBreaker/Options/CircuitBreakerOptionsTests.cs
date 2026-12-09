// <copyright file="CircuitBreakerOptionsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Tests.Operations.Resilience.CircuitBreaker.Options;

using Defra.Livestock.Sdk.Strategies.Operations.Resilience.CircuitBreaker.Options;

public class CircuitBreakerOptionsTests
{
    [Fact]
    public void Constructor_WithoutValues_ShouldSetDefaults()
    {
        // Act
        var options = new CircuitBreakerOptions();

        // Assert
        options.ShouldSatisfyAllConditions(
            x => x.ConsecutiveFailureThreshold.ShouldBeNull(),
            x => x.FailureRatio.ShouldBeNull(),
            x => x.SamplingDurationMs.ShouldBeNull(),
            x => x.MinimumThroughput.ShouldBeNull(),
            x => x.DurationOfBreakMs.ShouldBe(30_000));
    }

    [Fact]
    public void Initializer_WithValues_ShouldSetProperties()
    {
        // Act
        var options = new CircuitBreakerOptions
        {
            ConsecutiveFailureThreshold = 3,
            FailureRatio = 0.5,
            SamplingDurationMs = 10_000,
            MinimumThroughput = 8,
            DurationOfBreakMs = 60_000,
        };

        // Assert
        options.ShouldSatisfyAllConditions(
            x => x.ConsecutiveFailureThreshold.ShouldBe(3),
            x => x.FailureRatio.ShouldBe(0.5),
            x => x.SamplingDurationMs.ShouldBe(10_000),
            x => x.MinimumThroughput.ShouldBe(8),
            x => x.DurationOfBreakMs.ShouldBe(60_000));
    }
}
