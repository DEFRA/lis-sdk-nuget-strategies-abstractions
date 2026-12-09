// <copyright file="ICircuitBreakerStrategy.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Operations.Resilience.CircuitBreaker;

using Defra.Livestock.Sdk.Strategies.Operations.Base;
using Defra.Livestock.Sdk.Strategies.Operations.Resilience.CircuitBreaker.Options;
using Defra.Livestock.Sdk.Strategies.Operations.Resilience.CircuitBreaker.Policies;

public interface ICircuitBreakerStrategy<in TService> : IStrategy<TService, ICircuitBreakerStrategy<TService>>
    where TService : class
{
    ICircuitBreakerStrategy<TService> WithCircuitKey(string circuitKey);

    ICircuitBreakerStrategy<TService> WithPolicy(ICircuitBreakerPolicy policy);

    ICircuitBreakerStrategy<TService> WithOptions(CircuitBreakerOptions options);

    ICircuitBreakerStrategy<TService> WithAction(Func<CancellationToken, Task> action);

    ICircuitBreakerStrategy<TService> WithAction<TResult>(Func<CancellationToken, Task<TResult>> action);

    ICircuitBreakerStrategy<TService> WithConsecutiveFailureThreshold(int consecutiveFailureThreshold);

    ICircuitBreakerStrategy<TService> WithFailureRatio(double failureRatio);

    ICircuitBreakerStrategy<TService> WithSamplingDuration(int samplingDurationMs);

    ICircuitBreakerStrategy<TService> WithMinimumThroughput(int minimumThroughput);

    ICircuitBreakerStrategy<TService> WithDurationOfBreak(int durationOfBreakMs);

    ICircuitBreakerStrategy<TService> WithHandledException<TException>()
        where TException : Exception;

    ICircuitBreakerStrategy<TService> WithHandledException(Func<Exception, bool> predicate);

    ICircuitBreakerStrategy<TService> WithHandledException(Func<Exception, CancellationToken, bool> predicate);

    ICircuitBreakerStrategy<TService> WithExcludedException<TException>()
        where TException : Exception;

    ICircuitBreakerStrategy<TService> WithExcludedException(Func<Exception, bool> predicate);

    ICircuitBreakerStrategy<TService> WithExcludedException(Func<Exception, CancellationToken, bool> predicate);

    ICircuitBreakerStrategy<TService> WithHandledResult<TResult>(Func<TResult, bool> predicate);

    ICircuitBreakerStrategy<TService> WithFallback(Func<CancellationToken, Task> fallbackAction);

    ICircuitBreakerStrategy<TService> WithFallback<TResult>(Func<CancellationToken, Task<TResult>> fallbackAction);

    ICircuitBreakerStrategy<TService> OnBreak(Action<Exception?, TimeSpan> onBreakAction);

    ICircuitBreakerStrategy<TService> OnReset(Action onResetAction);

    ICircuitBreakerStrategy<TService> OnHalfOpen(Action onHalfOpenAction);

    Task Execute();

    Task<TResult> Execute<TResult>();
}
