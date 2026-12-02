// <copyright file="PagedResults.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Responses.Pagination;

using System.ComponentModel;

public class PagedResults<T>(IEnumerable<T> items, int totalCount, int totalPages, int pageNumber, int pageSize)
{
    [Description("The collection of items in the returned page")]
    public IEnumerable<T> Items { get; } = items;

    [Description("The total number of items in the results")]
    public int TotalCount { get; } = totalCount;

    [Description("The total number of pages in the results")]
    public int TotalPages { get; } = totalPages;

    [Description("The page number returned")]
    public int PageNumber { get; } = pageNumber;

    [Description("The page size returned")]
    public int PageSize { get; } = pageSize;
}
