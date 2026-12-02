// <copyright file="RequestValidationException.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions.Base;
using Defra.Livestock.Sdk.Strategies.Validation;

public class RequestValidationException : StrategyPreConditionException
{
    public RequestValidationException(string message)
        : this(message, [])
    {
    }

    public RequestValidationException(string message, List<RequestValidationFailure> errors)
        : base(message)
    {
        Errors = errors;
    }

    public RequestValidationException(
        string message,
        List<RequestValidationFailure> errors,
        bool appendDefaultMessage)
        : base(appendDefaultMessage ? $"{message} {BuildErrorMessage(errors)}" : message)
    {
        Errors = errors;
    }

    public RequestValidationException(List<RequestValidationFailure> errors)
        : base(BuildErrorMessage(errors))
    {
        Errors = errors;
    }

    public IEnumerable<RequestValidationFailure> Errors { get; private set; }

    private static string BuildErrorMessage(List<RequestValidationFailure> errors)
    {
        var arr = errors.Select(x =>
            $"{Environment.NewLine} -- {x.PropertyName}: {x.ErrorMessage} Severity: {x.Severity.ToString()}");

        return "Validation failed: " + string.Join(string.Empty, arr);
    }
}
