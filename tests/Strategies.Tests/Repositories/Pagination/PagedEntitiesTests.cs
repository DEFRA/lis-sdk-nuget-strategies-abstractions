// <copyright file="PagedEntitiesTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Tests.Repositories.Pagination;

using Defra.Livestock.Sdk.Strategies.Repositories.Pagination;

public class PagedEntitiesTests
{
    [Fact]
    public void Constructor_ShouldSetAllPropertiesCorrectly()
    {
        // Arrange
        var items = new List<string> { "item1", "item2" };

        const int totalCount = 20;
        const int totalPages = 2;
        const int pageNumber = 1;
        const int pageSize = 10;

        // Act
        var pagedEntities = new PagedEntities<string>(items, totalCount, totalPages, pageNumber, pageSize);

        // Assert
        pagedEntities.ShouldSatisfyAllConditions(
            x => x.Items.ShouldBeSameAs(items),
            x => x.TotalCount.ShouldBe(totalCount),
            x => x.TotalPages.ShouldBe(totalPages),
            x => x.PageNumber.ShouldBe(pageNumber),
            x => x.PageSize.ShouldBe(pageSize));
    }
}
