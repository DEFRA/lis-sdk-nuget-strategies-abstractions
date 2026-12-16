# lis-sdk-nuget-strategies-abstractions

`Defra.Livestock.Sdk.Strategies.Abstractions` is a .NET package of contracts for building service operations as fluent strategies: repository access, REST and SOAP calls, and circuit breakers. It is part of the Livestock Information Service (LIS), which lets livestock keepers, owners, agents and delegates record and manage their animals.

The package contains interfaces, simple models, exceptions and a few extension methods. The implementations are in [`Defra.Livestock.Sdk.Strategies`](https://github.com/DEFRA/lis-sdk-nuget-strategies). Reference this package on its own when a project needs the contracts but not the implementation.

## Installation

```bash
dotnet add package Defra.Livestock.Sdk.Strategies.Abstractions
```

The package targets `net10.0`. Its only runtime dependency is `Microsoft.Extensions.Logging.Abstractions`.

There is nothing to configure or register for this package. To run strategies, register the implementations from `Defra.Livestock.Sdk.Strategies`.

Namespaces omit the `.Abstractions` suffix: types live under `Defra.Livestock.Sdk.Strategies`.

## Usage

Inject a factory, set any defaults, build a strategy for one operation, configure it and execute it.

| Factory | Builds |
|---|---|
| `IRepoStrategyFactory<TService>` | Create, update, upsert, get, get-list and get-paged repository strategies |
| `IRestStrategyFactory<TService>` | `IRestStrategy<TService>` |
| `ISoapStrategyFactory<TService>` | `ISoapStrategy<TService>` |
| `ICircuitBreakerStrategyFactory<TService>` | `ICircuitBreakerStrategy<TService>` |

`TService` is the class that uses the strategy, and sets the logger category. The factories are in `Defra.Livestock.Sdk.Strategies.Operations`.

Every strategy needs a logger, set with `WithDefaultLogger` on the factory or `WithLogger` on the strategy. All strategies support these options:

| Option | Purpose |
|---|---|
| `WithLogger`, `WithCancellationToken`, `WithActionDescription` | Logging and cancellation |
| `WithOperatorContext`, `WithRequiresAuthenticatedOperator` | Identify the current operator and require them to be authenticated |
| `WithRequestValidation` | Validate the request |
| `WithBeforeExecute`, `WithAfterExecute` | Run code before or after the operation |
| `When` | Apply configuration conditionally, with an optional else branch |

### Repository operations

This service reads and updates an entity:

```csharp
using Defra.Livestock.Sdk.Strategies.Operations;
using Defra.Livestock.Sdk.Strategies.Repositories;
using Defra.Livestock.Sdk.Strategies.Requests;
using Microsoft.Extensions.Logging;

public class Holding
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
}

public class RenameHolding : OperationById<Guid>
{
    public string Name { get; set; } = string.Empty;
}

public interface IHoldingRepository : IRepoGettable<Holding>, IRepoUpdatable<Holding>;

public class HoldingService(
    IRepoStrategyFactory<HoldingService> strategies,
    IHoldingRepository repository,
    ILogger<HoldingService> logger)
{
    public Task<Holding> Get(IOperationById<Guid> request, CancellationToken cancellationToken) =>
        strategies
            .WithDefaultLogger(logger)
            .WithDefaultEntityDescription("holding")
            .BuildGetStrategy<Holding>()
            .WithCancellationToken(cancellationToken)
            .WithRepository(repository)
            .WithRequest(request)
            .WithEntityFilter(holding => holding.Id == request.Id)
            .Execute();

    public Task<Holding> Rename(RenameHolding request, CancellationToken cancellationToken) =>
        strategies
            .WithDefaultLogger(logger)
            .WithDefaultEntityDescription("holding")
            .BuildUpdateStrategy<Holding>()
            .WithCancellationToken(cancellationToken)
            .WithRepository(repository)
            .WithRequest(request)
            .WithEntityFilter(holding => holding.Id == request.Id)
            .WithBusinessRules(rules => rules.Add(holding => !holding.IsClosed, "Holding must be open"))
            .WithUpdate(holding => holding.Name = request.Name)
            .Execute();
}
```

Repositories implement only the capabilities they support:

| Strategy | Repository must implement |
|---|---|
| Create | `IRepoCreatable<TEntity>` |
| Get | `IRepoGettable<TEntity>` |
| Get list | `IRepoListable<TEntity>` |
| Get paged | `IRepoPageable<TEntity>` |
| Update | `IRepoGettable<TEntity>` and `IRepoUpdatable<TEntity>` |
| Upsert | `IRepoGettable<TEntity>`, `IRepoCreatable<TEntity>` and `IRepoUpdatable<TEntity>` |

### Rules

Rules are added through a builder on the strategy, either inline or as reusable `EntityPredicateRule<TEntity>` and `EntityReferenceRule<TEntity>` objects.

| Option | Available on |
|---|---|
| `WithExistenceRules` | Get, update, upsert |
| `WithReferenceRules` | Create, update, upsert |
| `WithConflictRules` | Update, upsert |
| `WithBusinessRules` | Update, upsert |

### REST, SOAP and circuit breakers

This service makes a REST call inside a circuit breaker:

```csharp
using Defra.Livestock.Sdk.Strategies.Exceptions;
using Defra.Livestock.Sdk.Strategies.Operations;

public record Movement(Guid Id);

public class MovementClient(
    IRestStrategyFactory<MovementClient> rest,
    ICircuitBreakerStrategyFactory<MovementClient> circuitBreakers)
{
    public Task<Movement> Get(Guid id, CancellationToken cancellationToken) =>
        circuitBreakers
            .BuildCircuitBreakerStrategy()
            .WithCancellationToken(cancellationToken)
            .WithCircuitKey("movements")
            .WithConsecutiveFailureThreshold(5)
            .WithDurationOfBreak(30_000) // milliseconds
            .WithHandledException<RestRequestException>()
            .WithAction(token => rest
                .BuildRestStrategy()
                .WithCancellationToken(token)
                .WithBaseUrl("https://movements.example")
                .WithResourceUrl($"/movements/{id}")
                .WithGet()
                .Execute<Movement>())
            .Execute<Movement>();
}
```

The example assumes both factories were registered with a default logger. REST and SOAP strategies share options for base URL, API key, basic authentication, headers, media type and timeout. SOAP strategies also support XSD schema validation and payload and response transformers.

### Pagination

- `PagedQuery` is the request model: `PageNumber`, `PageSize`, `OrderBy` and `OrderByDescending`. Pass it to a get-paged strategy with `WithRequest`.
- `QueryablePagingExtensions.ToPaged` helps repositories implement `IRepoPageable<TEntity>`. It orders and pages an `IQueryable<T>` into `PagedEntities<T>`, and takes delegates for the async count and list calls so that the package does not depend on an ORM.
- `PagedEntitiesExtensions.ToPagedResults` maps `PagedEntities<T>` to a `PagedResults<T>` response.

### Supporting types

- `IOperatorContext` exposes the current `Operator`: ID, name, email, roles and whether they are authenticated.
- `RequestValidationResult` collects `RequestValidationFailure` entries. `IsValid` is true only when there are none, so a `Warning` or `Info` entry also makes a result invalid.
- `ExpressionExtensions.AndAlso` combines two predicate expressions, for example to build an entity filter.

### Exceptions

Calling services can catch these types and map them to HTTP responses. They are in `Defra.Livestock.Sdk.Strategies.Exceptions`, with base types in `Exceptions.Base`.

| Type | Base | Meaning |
|---|---|---|
| `RequestValidationException` | `StrategyPreConditionException` | Request validation failed; see `Errors` |
| `EntityNotFoundException` | `StrategyPreConditionException` | The requested entity does not exist |
| `ExistenceRuleException` | `StrategyPreConditionException` | An existence rule failed |
| `ReferenceRuleException` | `StrategyPreConditionException` | A referenced entity does not exist |
| `ConflictRuleException` | `StrategyPreConditionException` | A conflict rule failed |
| `BusinessRuleException` | `StrategyPreConditionException` | A business rule failed |
| `SoapSchemaBuilderException` | `StrategyPreConditionException` | A SOAP schema could not be built |
| `RestRequestException`, `SoapRequestException` | `HttpClientException` | The request failed |
| `RestResponseException`, `SoapResponseException` | `HttpClientException` | The service returned an error, or a response without the required content |
| `CircuitBreakerOpenException` | `Exception` | The circuit is open, so the call was rejected |

## Development

You need the .NET 10 SDK; [global.json](https://github.com/DEFRA/lis-sdk-nuget-strategies-abstractions/blob/main/global.json) sets the version.

### Build and test

```bash
dotnet build Strategies.Abstractions.slnx
dotnet test --solution Strategies.Abstractions.slnx
```

Tests use xUnit v3 on Microsoft Testing Platform (MTP), with Shouldly and NSubstitute. `global.json` selects MTP for `dotnet test`, so test options go straight after the command, without `--`. For example, CI collects coverage and a TRX report with:

```bash
dotnet test --solution Strategies.Abstractions.slnx --coverage --coverage-output-format xml --report-trx --results-directory coverage
```

The test project is an MTP executable, so after a build you can also run it directly, with the same options:

```bash
dotnet tests/Strategies.Tests/bin/Debug/net10.0/Defra.Livestock.Sdk.Strategies.Abstractions.Tests.dll --help
```

### Try a change in a consuming service

Clone [lis-dev](https://github.com/DEFRA/lis-dev) and start `nuget-server` from its compose stack. It listens on port 5555 and is already listed in lis-dev's `nuget.config`. Then pack and push a local version:

```bash
dotnet pack src/Strategies/Strategies.csproj -c Release -o ./artifacts /p:Version=0.0.0-local.1
dotnet nuget push "./artifacts/*.nupkg" --source http://localhost:5555/v3/index.json --api-key LOCAL-NUGET-API-KEY
```

Reference that version from the consuming service.

### Code style

The build runs the .NET recommended analyzers, StyleCop and SonarAnalyzer, and treats warnings as errors. Check formatting with:

```bash
dotnet format Strategies.Abstractions.slnx --verify-no-changes
```

Rule suppressions are in the `Directory.Build.props` files and `.editorconfig`, most with a comment giving the reason.

### Public API changes

`Microsoft.CodeAnalysis.PublicApiAnalyzers` tracks the public surface, so that API changes are visible in review. Every merge to `main` enters the release pipeline, so update the API files in the same pull request as the code:

- **Additions:** add the type and each public member to `src/Strategies/PublicAPI.Shipped.txt`. The RS0016 code fix writes them to `PublicAPI.Unshipped.txt`; move them across before merging.
- **Removals:** keep the shipped entry and add a matching `*REMOVED*` entry to `PublicAPI.Unshipped.txt`.
- Keep `#nullable enable` at the top of both files. Apart from that line and `*REMOVED*` entries, `PublicAPI.Unshipped.txt` should be empty.

Review breaking changes explicitly, because consuming services may depend on earlier versions.

## Contributing

1. Branch from `main`, using `feature/LREG-<ticket>-<short-kebab-description>` or `hotfix/LREG-<ticket>-<short-kebab-description>`. `LREG` must be uppercase, because the GitHub ruleset rejects other branch names.
2. Follow the [Defra software development standards](https://github.com/DEFRA/software-development-standards).
3. Rebase onto `main` rather than merging it in.
4. Open a pull request against `main`. CI and the Sonar quality gate must pass before merge.

## Pipelines and releases

| Workflow | Trigger | Result |
|---|---|---|
| [Prerelease](https://github.com/DEFRA/lis-sdk-nuget-strategies-abstractions/blob/main/.github/workflows/prerelease.yml) | Push to `feature/**` or `hotfix/**` | Builds, tests, runs Sonar and tags a prerelease version |
| [Pull Request Validation](https://github.com/DEFRA/lis-sdk-nuget-strategies-abstractions/blob/main/.github/workflows/pull-request.yml) | Pull request to `main` | Builds, tests and runs Sonar as a required check |
| [Release](https://github.com/DEFRA/lis-sdk-nuget-strategies-abstractions/blob/main/.github/workflows/release.yml) | Pull request merged to `main` | Builds, tests, runs Sonar and tags a stable version |
| [Publish](https://github.com/DEFRA/lis-sdk-nuget-strategies-abstractions/blob/main/.github/workflows/publish.yml) | Push of a `*.*.*` tag | Publishes the package to NuGet |

Versions are calculated by the pipeline, and commits are tagged only when validation and the quality gate pass. Dependabot branches receive patch versions, and their pull request validation uses the label `dependabot-alpha.<run>.<attempt>`. Feature and hotfix prereleases require an LREG ticket.

Publishing uses the artifact built from the tagged commit by a successful prerelease or release run, and waits for that run to finish.

The workflows use composite actions from [lis-github-actions](https://github.com/DEFRA/lis-github-actions), all pinned to the same release commit. Dependabot groups updates to them into one pull request. If you update them by hand, change every `uses:` reference together.

NuGet trusted publishing must be configured with:

| Setting | Value |
|---|---|
| Repository owner | `DEFRA` |
| Repository | `lis-sdk-nuget-strategies-abstractions` |
| Workflow | `publish.yml` |
| Environment | `release` |

The `NUGET_USERNAME` secret identifies the policy creator. The publishing job must stay in this repository, because NuGet rejects authentication from a reusable workflow hosted in another one.

## Licence

THIS INFORMATION IS LICENSED UNDER THE CONDITIONS OF THE OPEN GOVERNMENT LICENCE found at:

<http://www.nationalarchives.gov.uk/doc/open-government-licence/version/3>

The following attribution statement MUST be cited in your products and applications when using this information.

> Contains public sector information licensed under the Open Government licence v3

### About the licence

The Open Government Licence (OGL) was developed by the Controller of His Majesty's Stationery Office (HMSO) to enable information providers in the public sector to license the use and re-use of their information under a common open licence.

It is designed to encourage use and re-use of information freely and flexibly, with only a few conditions.
