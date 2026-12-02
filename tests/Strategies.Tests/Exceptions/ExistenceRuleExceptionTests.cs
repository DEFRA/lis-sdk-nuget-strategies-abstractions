// <copyright file="ExistenceRuleExceptionTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Tests.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions;

public class ExistenceRuleExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_ShouldSetMessageProperty()
    {
        // Arrange
        const string message = "Entity does not exist";

        // Act
        var exception = new ExistenceRuleException(message);

        // Assert
        exception.Message.ShouldBe(message);
    }
}
