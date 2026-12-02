// <copyright file="EntityReferenceRule.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Repositories.Rules;

using System.Linq.Expressions;
using Defra.Livestock.Sdk.Strategies.Rules;

public class EntityReferenceRule<TEntity>(
    IRepoGettable<TEntity> repository,
    Expression<Func<TEntity, bool>> predicate,
    string description)
    : IReferenceRule
    where TEntity : class
{
    public string Description { get; } = description;

    public Func<CancellationToken, Task<bool>> Validator =>
        async cancellationToken =>
            await Repository.GetSingle(Predicate, cancellationToken) != null;

    private IRepoGettable<TEntity> Repository { get; } = repository;

    private Expression<Func<TEntity, bool>> Predicate { get; } = predicate;
}
