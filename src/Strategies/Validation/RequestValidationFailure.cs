// <copyright file="RequestValidationFailure.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Validation;

public class RequestValidationFailure(string propertyName, string errorMessage, object? attemptedValue = null)
{
    public RequestValidationFailureSeverity Severity { get; set; } = RequestValidationFailureSeverity.Error;

    public string PropertyName { get; set; } = propertyName;

    public string ErrorMessage { get; set; } = errorMessage;

    public object? AttemptedValue { get; set; } = attemptedValue;

    public object? CustomState { get; set; }

    public string? ErrorCode { get; set; }

    public Dictionary<string, object>? FormattedMessagePlaceholderValues { get; set; }

    public override string ToString()
    {
        return ErrorMessage;
    }
}
