// <copyright file="EntityPredicateRule.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Repositories.Rules;

using Defra.Livestock.Sdk.Strategies.Rules;

public class EntityPredicateRule<TEntity>(
    Func<TEntity, bool> predicate,
    string description,
    string? errorMessage = null)
    : IPredicateRule<TEntity>
    where TEntity : class
{
    public Func<TEntity, bool> Predicate { get; } = predicate;

    public string Description { get; } = description;

    public string? ErrorMessage { get; } = errorMessage;
}
