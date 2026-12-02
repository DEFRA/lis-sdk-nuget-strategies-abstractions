// <copyright file="ICircuitBreakerPolicyFactory.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Operations.Resilience.CircuitBreaker.Policies;

public interface ICircuitBreakerPolicyFactory
{
    public ICircuitBreakerPolicy CreateHttpPolicy();
}
