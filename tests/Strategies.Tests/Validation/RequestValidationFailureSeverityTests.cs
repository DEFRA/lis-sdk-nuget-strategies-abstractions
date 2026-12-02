// <copyright file="RequestValidationFailureSeverityTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Tests.Validation;

using Defra.Livestock.Sdk.Strategies.Validation;

public class RequestValidationFailureSeverityTests
{
    [Fact]
    public void EnumValues_ShouldHaveExpectedNamesAndValues()
    {
        // Assert
        ((int)RequestValidationFailureSeverity.Error).ShouldBe(0);
        ((int)RequestValidationFailureSeverity.Warning).ShouldBe(1);
        ((int)RequestValidationFailureSeverity.Info).ShouldBe(2);

        Enum.GetNames<RequestValidationFailureSeverity>().ShouldBe(["Error", "Warning", "Info"]);
    }
}
