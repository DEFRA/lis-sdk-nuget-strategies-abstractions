// <copyright file="IHttpStrategy.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Operations.Http.Base;

using Defra.Livestock.Sdk.Strategies.Operations.Base;

public interface IHttpStrategy<in TService, out TParent> : IStrategy<TService, TParent>
    where TService : class
    where TParent : class
{
    TParent WithApiDescription(string apiDescription);

    TParent WithBaseUrl(string baseUrl);

    TParent WithApiKey(string apiKey);

    TParent WithApiKey(Func<bool> expression, string apiKey);

    TParent WithBasicAuth(string username, string password);

    TParent WithHeader(string name, string value);

    TParent WithMediaType(string mediaType);

    TParent WithTimeout(int timeoutMs);
}
