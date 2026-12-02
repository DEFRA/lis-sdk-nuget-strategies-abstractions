// <copyright file="SoapSchemaBuilderExceptionTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Tests.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions;

public class SoapSchemaBuilderExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_ShouldSetMessageProperty()
    {
        // Arrange
        const string message = "SOAP schema error";

        // Act
        var exception = new SoapSchemaBuilderException(message);

        // Assert
        exception.ShouldSatisfyAllConditions(
            x => x.Message.ShouldBe(message),
            x => x.InnerException.ShouldBeNull());
    }

    [Fact]
    public void Constructor_WithMessageAndInnerException_ShouldSetProperties()
    {
        // Arrange
        const string message = "SOAP schema error with inner";
        var innerException = new FormatException("Schema format error");

        // Act
        var exception = new SoapSchemaBuilderException(message, innerException);

        // Assert
        exception.ShouldSatisfyAllConditions(
            x => x.Message.ShouldBe(message),
            x => x.InnerException.ShouldBeSameAs(innerException));
    }
}
