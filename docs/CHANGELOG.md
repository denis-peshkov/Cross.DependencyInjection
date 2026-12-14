# Changelog — Cross.DependencyInjection

Published versions: [GitHub Releases](https://github.com/denis-peshkov/Cross.DependencyInjection/releases).

---

## v8.0.0 — 14 Dec 2026

### Library

- Multi-target `net6.0`–`net11.0` (was `net7.0` only).
- Per-TFM `Microsoft.Extensions.DependencyInjection.Abstractions` (6.0.0 / 7.0.0 / 8.0.2 / 9.0.14 / 10.0.14 / 11.0.1).
- `ScopeServiceProviderAccessorContext` restores the previous ambient `IServiceProvider` on dispose (nested contexts safe).
- License changed from MIT to Apache-2.0 (`LICENSE.md`, nuspec SPDX).

### Tests

- Added `Cross.DependencyInjection.Tests` (accessor get/set, nested / single context dispose, double dispose, missing registration).

### Packaging / CI

- Pack metadata moved to `Cross.DependencyInjection/config.nuspec`; removed `_nuget/` scripts and old nuspec.
- Solution format: `Cross.DependencyInjection.sln` → `Cross.DependencyInjection.slnx`.
- `dotnet.yml`: SDKs 6–11, GitVersion 6.8.2, Sonar `Cross.DependencyInjection`, OIDC NuGet login, stable tag push on `master`.
- GitVersion: `next-version: 8.0.0`; branch policy aligned with `master` / `dev` / `release` / `hotfix`.

### Documentation

- `ReleaseNotes.txt` → `docs/CHANGELOG.md`.
- README rewritten for Cross.DependencyInjection (badges, TFM badge, usage for accessor / scope context, Apache-2.0).

### Repository

- Added `.editorconfig`, `.gitattributes`.
- Updated package icons (`icon.png`, `icon.svg`).

---

## v7.0.1 — 18 May 2024

### CI / packaging

- Fix pipeline build / NuGet publish ([#1](https://github.com/denis-peshkov/Cross.DependencyInjection/pull/1)).

---

## v7.0.0 — 3 May 2024

### Library

- Initial version: `IScopeServiceProviderAccessor`, `ScopeServiceProviderAccessor`, `ScopeServiceProviderAccessorContext`.
