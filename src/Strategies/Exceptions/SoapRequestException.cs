// <copyright file="SoapRequestException.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions.Base;

public sealed class SoapRequestException : HttpClientException
{
    public SoapRequestException(string message)
        : base(message)
    {
    }

    public SoapRequestException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
