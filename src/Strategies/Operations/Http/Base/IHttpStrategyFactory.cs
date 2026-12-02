// <copyright file="IHttpStrategyFactory.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Operations.Http.Base;

using Defra.Livestock.Sdk.Strategies.Operations.Base;

public interface IHttpStrategyFactory<in TService, out TParent> : IStrategyFactory<TService, TParent>
    where TService : class
    where TParent : class
{
    TParent WithDefaultApiDescription(string apiDescription);

    TParent WithDefaultBaseUrl(string baseUrl);

    TParent WithDefaultApiKey(string apiKey);

    TParent WithDefaultApiKey(Func<bool> expression, string apiKey);

    TParent WithDefaultBasicAuth(string username, string password);

    TParent WithDefaultMediaType(string mediaType);

    TParent WithDefaultTimeout(int timeoutMs);

    TParent WithDefaultVerboseOutput(Action<string, string?> verboseOutputAction);
}
