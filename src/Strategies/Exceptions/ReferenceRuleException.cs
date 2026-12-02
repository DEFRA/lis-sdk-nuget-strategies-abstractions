// <copyright file="ReferenceRuleException.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Strategies.Exceptions;

using Defra.Livestock.Sdk.Strategies.Exceptions.Base;

public sealed class ReferenceRuleException(string message)
    : StrategyPreConditionException(message);
