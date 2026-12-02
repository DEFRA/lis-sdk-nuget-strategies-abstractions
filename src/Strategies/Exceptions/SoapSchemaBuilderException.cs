// <copyright file="SoapSchemaBuilderException.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions.Base;

public sealed class SoapSchemaBuilderException : StrategyPreConditionException
{
    public SoapSchemaBuilderException(string message)
        : base(message)
    {
    }

    public SoapSchemaBuilderException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
