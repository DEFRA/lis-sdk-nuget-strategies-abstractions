// <copyright file="RestResponseException.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions.Base;

public sealed class RestResponseException : HttpClientException
{
    public RestResponseException(string message)
        : base(message)
    {
    }

    public RestResponseException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
