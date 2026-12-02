// <copyright file="RestRequestException.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions.Base;

public sealed class RestRequestException : HttpClientException
{
    public RestRequestException(string message)
        : base(message)
    {
    }

    public RestRequestException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
