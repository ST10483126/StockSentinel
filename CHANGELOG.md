# Changelog

All notable changes to StockSentinel are recorded here. Entries summarize changes committed on the current restructuring branch.

## [Unreleased]

### Added

- Replaced the Windows Forms prototype with a .NET 10 solution containing Core, Data, API, MVC, and xUnit projects.
- Added the initial inventory entities, EF Core SQL Server mappings, indexes, foreign-key delete behavior, and check constraints.
- Added pure expiry, stock, and loss calculators with Core unit tests.
- Added an EF Core design-time context factory, local `dotnet-ef` tool manifest, and `InitialCreate` migration.
- Added configurable migration-on-startup behavior to the API and MVC hosts, plus an API host-startup smoke test.
- Added CI workflow and project documentation, contribution guidance, security policy, and GitHub issue and pull request templates.

### Changed

- Reorganized the repository from the WinForms prototype into the multi-project ASP.NET Core structure.
- Refined the domain model, including an optional batch supplier and UTC movement timestamp.

### Fixed

- Pinned `System.Security.Cryptography.Pkcs` to patched version `10.0.13` to address the reported NuGet audit advisories.
