// <copyright file="PagedEntities.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Repositories.Pagination;

public class PagedEntities<TEntity>(List<TEntity> items, int totalCount, int totalPages, int pageNumber, int pageSize)
{
    public List<TEntity> Items { get; } = items;

    public int TotalCount { get; } = totalCount;

    public int TotalPages { get; } = totalPages;

    public int PageNumber { get; } = pageNumber;

    public int PageSize { get; } = pageSize;
}
