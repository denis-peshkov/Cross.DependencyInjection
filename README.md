[![License](https://img.shields.io/github/license/denis-peshkov/Cross.DependencyInjection)](LICENSE.md)
[![GitHub Release Date](https://img.shields.io/github/release-date/denis-peshkov/Cross.DependencyInjection?label=released)](https://github.com/denis-peshkov/Cross.DependencyInjection/releases)
[![NuGetVersion](https://img.shields.io/nuget/v/Cross.DependencyInjection.svg)](https://nuget.org/packages/Cross.DependencyInjection/)
[![NugetDownloads](https://img.shields.io/nuget/dt/Cross.DependencyInjection.svg)](https://nuget.org/packages/Cross.DependencyInjection/)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=Cross.DependencyInjection&metric=coverage)](https://sonarcloud.io/summary/new_code?id=Cross.DependencyInjection)
[![issues](https://img.shields.io/github/issues/denis-peshkov/Cross.DependencyInjection)](https://github.com/denis-peshkov/Cross.DependencyInjection/issues)
[![.NET PR](https://github.com/denis-peshkov/Cross.DependencyInjection/actions/workflows/dotnet.yml/badge.svg?event=pull_request)](https://github.com/denis-peshkov/Cross.DependencyInjection/actions/workflows/dotnet.yml)

![Size](https://img.shields.io/github/repo-size/denis-peshkov/Cross.DependencyInjection)
[![GitHub contributors](https://img.shields.io/github/contributors/denis-peshkov/Cross.DependencyInjection)](https://github.com/denis-peshkov/Cross.DependencyInjection/contributors)
[![GitHub commits since latest release (by date)](https://img.shields.io/github/commits-since/denis-peshkov/Cross.DependencyInjection/latest?label=new+commits)](https://github.com/denis-peshkov/Cross.DependencyInjection/commits/master)
![Activity](https://img.shields.io/github/commit-activity/w/denis-peshkov/Cross.DependencyInjection)
![Activity](https://img.shields.io/github/commit-activity/m/denis-peshkov/Cross.DependencyInjection)
![Activity](https://img.shields.io/github/commit-activity/y/denis-peshkov/Cross.DependencyInjection)

![TFM](https://img.shields.io/badge/TFM-net6.0%20%7C%20net7.0%20%7C%20net8.0%20%7C%20net9.0%20%7C%20net10.0%20%7C%20net11.0-512BD4)

# Cross.DependencyInjection

Ambient `IServiceProvider` accessor and disposable scope context for Microsoft.Extensions.DependencyInjection — so nested or async code can reach the current DI scope without passing `IServiceProvider` through every call.

## Features

- **`IScopeServiceProviderAccessor`** — get/set the ambient `IServiceProvider`.
- **`ScopeServiceProviderAccessor`** — default implementation (flows with async work).
- **`ScopeServiceProviderAccessorContext`** — disposable helper that assigns the current scope's provider and clears it on dispose.

## Install NuGet package

Install the _Cross.DependencyInjection_ [NuGet package](https://www.nuget.org/packages/Cross.DependencyInjection/) into your .NET project:

```powershell
Install-Package Cross.DependencyInjection
```

or

```bash
dotnet add package Cross.DependencyInjection
```

## Library usage

### Services registration

Register the accessor once (typically as a singleton):

```csharp
services.AddSingleton<IScopeServiceProviderAccessor, ScopeServiceProviderAccessor>();
```

### Scope context

When you create or enter a scope, wrap it so ambient code can resolve the same provider:

```csharp
using var scope = serviceProvider.CreateScope();
using (new ScopeServiceProviderAccessorContext(scope.ServiceProvider))
{
    // Code in this scope (including deeper calls / await) can resolve
    // IScopeServiceProviderAccessor and use .ServiceProvider for the current scope.
}
```

Nested contexts are supported: disposing an inner context restores the outer ambient provider.

Resolve the accessor where needed:

```csharp
var accessor = serviceProvider.GetRequiredService<IScopeServiceProviderAccessor>();
var current = accessor.ServiceProvider;
```

## Release notes

See [docs/CHANGELOG.md](docs/CHANGELOG.md) and [GitHub Releases](https://github.com/denis-peshkov/Cross.DependencyInjection/releases).

## License

This project is licensed under the Apache License 2.0 — see the [LICENSE.md](LICENSE.md) file for details.
