// <copyright file="EntityNotFoundExceptionTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Tests.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions;

public class EntityNotFoundExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_ShouldSetMessageProperty()
    {
        // Arrange
        const string message = "Entity not found";

        // Act
        var exception = new EntityNotFoundException(message);

        // Assert
        exception.Message.ShouldBe(message);
    }
}
