// <copyright file="CircuitBreakerOptions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Operations.Resilience.CircuitBreaker.Options;

public class CircuitBreakerOptions
{
    public int? ConsecutiveFailureThreshold { get; init; }

    public double? FailureRatio { get; init; }

    public int? SamplingDurationMs { get; init; }

    public int? MinimumThroughput { get; init; }

    public int DurationOfBreakMs { get; init; } = 30_000;
}
