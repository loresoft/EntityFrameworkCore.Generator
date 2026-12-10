# Overview

Entity Framework Core Generator (`efg`) is a .NET command-line tool that generates Entity Framework Core source files from an existing database.

## Features

- Database-first generation of the `DbContext`, entity classes and fluent mapping classes
- Safe regeneration: only generated `#region` blocks are replaced, so your own code is kept
- Rename-friendly: entity, property and `DbSet` renames made with refactoring tools are preserved
- Optional query extension methods for each primary key and index
- Optional read, create and update view models, [FluentValidation](https://docs.fluentvalidation.net/) validators and [AutoMapper](https://automapper.org/) profiles
- Support for SQL Server, PostgreSQL, MySQL, SQLite and Oracle
- Nullable reference types, file-scoped namespaces and XML documentation
- Native type mapping, including JSON primitive collections and complex types
- Custom output with C# script (`.csx`) templates

## Install

The tool is available on nuget.org as [EntityFrameworkCore.Generator](https://www.nuget.org/packages/EntityFrameworkCore.Generator/).  It requires the .NET 10 SDK or later.

```Shell
dotnet tool install --global EntityFrameworkCore.Generator
```

To update an existing installation

```Shell
dotnet tool update --global EntityFrameworkCore.Generator
```

After installing, the `efg` command is available.  Run `efg --help` for command line options.

## Usage

Create a `generation.yml` configuration file, then generate the source files from your database.

```Shell
efg initialize -c "<ConnectionString>" -p SqlServer
efg generate
```

See the [Quick Start](quickStart.md) for a full walk-through.

## Next Steps

- [Quick Start](quickStart.md) - install, configure and generate your first model
- [Database Connection](connectionString.md) - keep the connection string out of source control
- [Database Providers](providers.md) - provider names and connection string examples
- [Regeneration](regeneration.md) - how generated files are safely updated
- [Configuration File](configuration.md) - full `generation.yml` reference
- [Command Line Reference](commands.md) - `initialize` and `generate` options
