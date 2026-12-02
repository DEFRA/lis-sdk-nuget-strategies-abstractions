// <copyright file="IGetPagedRepoStrategy.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Operations.Repositories;

using System.Linq.Expressions;
using Defra.Livestock.Sdk.Strategies.Operations.Repositories.Base;
using Defra.Livestock.Sdk.Strategies.Repositories;
using Defra.Livestock.Sdk.Strategies.Repositories.Pagination;
using Defra.Livestock.Sdk.Strategies.Requests.Pagination;
using Defra.Livestock.Sdk.Strategies.Responses.Pagination;

public interface
    IGetPagedRepoStrategy<in TService, TEntity> :
    IRepoStrategy<TService, IGetPagedRepoStrategy<TService, TEntity>>
    where TService : class
    where TEntity : class
{
    IGetPagedRepoStrategy<TService, TEntity> WithRepository<TRepository>(TRepository repository)
        where TRepository : IRepoPageable<TEntity>;

    IGetPagedRepoStrategy<TService, TEntity> WithRequest<TRequest>(TRequest request)
        where TRequest : PagedQuery;

    IGetPagedRepoStrategy<TService, TEntity> WithEntityFilter(Expression<Func<TEntity, bool>> entityFilter);

    Task<PagedEntities<TEntity>> Execute<TOrderBy>(Expression<Func<TEntity, TOrderBy>> orderBy);

    Task<PagedResults<TResult>> ExecuteAndMap<TResult, TOrderBy>(
        Func<TEntity, TResult> map,
        Expression<Func<TEntity, TOrderBy>> orderBy)
        where TResult : class;

    Task<TResult> ExecuteAndTransform<TResult, TOrderBy>(
        Func<PagedEntities<TEntity>, TResult> transform,
        Expression<Func<TEntity, TOrderBy>> orderBy)
        where TResult : class;
}
