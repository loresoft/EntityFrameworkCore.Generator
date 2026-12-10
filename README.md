# Entity Framework Core Generator

.NET command-line (CLI) tool to generate an Entity Framework Core model from an existing database.

[![Build Project](https://github.com/loresoft/EntityFrameworkCore.Generator/actions/workflows/dotnet.yml/badge.svg)](https://github.com/loresoft/EntityFrameworkCore.Generator/actions/workflows/dotnet.yml)

[![NuGet Version](https://img.shields.io/nuget/v/EntityFrameworkCore.Generator.svg?style=flat-square)](https://www.nuget.org/packages/EntityFrameworkCore.Generator/)

[![Coverage Status](https://coveralls.io/repos/github/loresoft/EntityFrameworkCore.Generator/badge.svg)](https://coveralls.io/github/loresoft/EntityFrameworkCore.Generator)

## Features

- Database-first generation of the `DbContext`, entity classes and fluent mapping classes
- Safe regeneration via region replacement
- Safe renaming via mapping file parsing
- Optional query extension methods for keys and indexes
- Optional read, create and update view models
- Optional FluentValidation validators and AutoMapper profiles
- SQL Server, PostgreSQL, MySQL, SQLite and Oracle support
- Custom output with C# script templates

## Documentation

The full documentation is available at [efg.loresoft.com](https://efg.loresoft.com)

- [Quick Start](https://efg.loresoft.com/quickStart/)
- [Database Connection](https://efg.loresoft.com/connectionString/)
- [Configuration File](https://efg.loresoft.com/configuration/)
- [Command Line Reference](https://efg.loresoft.com/commands/)

## Installation

Install the tool from nuget.org.  It requires the .NET 10 SDK or later.

```Shell
dotnet tool install --global EntityFrameworkCore.Generator
```

After the tool is installed, the `efg` command is available.  Run `efg --help` for command line options.

## Initialize Command

The `initialize` command creates the `generation.yml` configuration file.  The configuration file has many options to configure the generated output.  See the [configuration file](https://efg.loresoft.com/configuration/) documentation for more details.

```Shell
efg initialize -c <ConnectionString> -p <Provider>
```

Replace `<ConnectionString>` with a valid database connection string and `<Provider>` with `SqlServer`, `PostgreSQL`, `MySQL`, `Sqlite` or `Oracle`.

By default the connection string is saved in `generation.yml`.  To keep it out of source control, add `--id <UserSecretsId>` to save it to the user secrets file instead.  See [Database Connection](https://efg.loresoft.com/connectionString/).

## Generate Command

The `generate` command creates source code files from the database schema using the `generation.yml` configuration file in the current directory.

```Shell
efg generate
```

### Generation Output

With the configuration created by `initialize`, the following files are generated.  Most of the output names and locations can be customized in the [configuration file](https://efg.loresoft.com/configuration/).

```Text
Data/
  {Context}.cs                     DbContext with a DbSet for each entity
  Entities/{Entity}.cs             entity class for each table or view
  Mapping/{Entity}Map.cs           fluent mapping configuration
  Queries/{Entity}Extensions.cs    query extension methods
Domain/
  Models/{Entity}ReadModel.cs      read view model
  Models/{Entity}CreateModel.cs    create view model
  Models/{Entity}UpdateModel.cs    update view model
  Validation/{Model}Validator.cs   FluentValidation validators
  Mapping/{Entity}Profile.cs       AutoMapper profile
```

## Regeneration

Entity Framework Core Generator supports safe regeneration via region replacement and source code parsing.  A typical project goes through many database changes.  Being able to regenerate the entities and related files is a huge time saver.

### Region Replacement

All the templates output regions on first generation.  On future regeneration, only the regions are replaced.  This keeps any other changes you've made to the source file.

Example of a generated entity class

```C#
public partial class Status
{
    public Status()
    {
        #region Generated Constructor
        Tasks = new HashSet<Task>();
        #endregion
    }

    #region Generated Properties
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public byte[] RowVersion { get; set; } = null!;
    #endregion

    #region Generated Relationships
    public virtual ICollection<Task> Tasks { get; set; }
    #endregion
}
```

When the `generate` command is run again, the `Generated Constructor`, `Generated Properties` and `Generated Relationships` regions are replaced with the current output of the template.  Any changes outside those regions are preserved.

### Source Parsing

To preserve entity, property and DbContext renames, the `generate` command parses any existing mapping and DbContext classes to capture how things are named.  This lets you use the full extent of your editor's refactoring tools to rename things as you like.  Then, when regenerating, those changes won't be lost.

## Database Providers

Entity Framework Core Generator supports the following databases.  The database schema is loaded with [SchemaSaurus](https://github.com/loresoft/SchemaSaurus).

- SQL Server
- PostgreSQL
- MySQL
- SQLite
- Oracle

The provider can be set via command line or via the [configuration file](https://efg.loresoft.com/configuration/).

Set via command line

```Shell
efg generate -c <ConnectionString> -p <Provider>
```

Set in configuration file

```YAML
database:
  connectionString: 'Data Source=(local);Initial Catalog=Tracker;Integrated Security=True'
  provider: SqlServer
```

## View Models

Entity Framework Core Generator supports generating [Read](https://efg.loresoft.com/md/read/), [Create](https://efg.loresoft.com/md/create/) and [Update](https://efg.loresoft.com/md/update/) view models from an entity.  Many projects rely on view models to shape data.  The model templates can be used to quickly get the basic view models created.  The model templates also support regeneration so any database change can easily be synced to the view models.
## Change Log

### Version 8.0

- add support for .NET 10 while continuing to target .NET 8
- update generated Entity Framework dependencies for Entity Framework Core 10
- load database schema metadata from [SchemaSaurus](https://github.com/loresoft/SchemaSaurus) instead of Entity Framework Core Design
- remove direct Entity Framework Core dependencies from the tool; Entity Framework Core packages are only needed by generated projects
- add Oracle database provider support
- add entity `typeMapping` configuration for mapping native database types to generated .NET types
- add `typeMapping` `propertyMapping` and `propertyMappingAnnotation` to generate `PrimitiveCollection`, `ComplexProperty` and `ComplexCollection` JSON column mappings
- generated projects may need matching current Entity Framework Core and provider package versions

### Version 7.0

- support for .net 9
- update project to use nullable reference types
- Breaking change to configuration file.  The `database.exclude` section now has a `database.exclude.tables` and `database.exclude.columns` section.  

configuration file update example:

```YAML
database:
  # exclude tables or columns
  exclude:
    # list of expressions for tables to exclude, source is Schema.TableName
    tables:
      - exact: dbo.SchemaVersions
      - regex: dbo\.SchemaVersions$
    # list of expressions for columns to exclude, source is Schema.TableName.ColumnName
    columns:
      - exact: dbo.User.Password
      - regex: dbo\.User\.Password$
```

### Version 6.0

- upgrade to .net 8
- add option to turn off temporal table mapping
- add rowversion options, ByteArray|Long|ULong
- add script template merge

### Version 5.0

- add support for navigation property renames
- update generated query methods to support CancellationToken
- add support for temporal tables
- add regex clean support for table and column names

### Version 4.5

- add support for nullable reference types

### Version 4.0

- upgrade projects to .net 6

### Version 3.1

- Breaking change to generated mapping constants
  - `TableName` is now `Table.Name`
  - `TableSchema` is now `Table.Schema`
  - `Column{Name}` is now `Columns.{Name}`
- add additional automapper for read model to update model

### Version 3.0

- Add `Table.Name` and `Table.Schema` variable support in yaml configuration.
- Add entity name option to control the name of the entity.  Leave blank to use previous generate logic. Set under the entity -> name yaml settings.
- Add exclude table support.  Set under the database -> exclude yaml settings.
- Include and Exclude expression can now be `exact` or `regex`.  When exact, will be direct string match.  When regex, will use regular expression to match. Default is regex for legacy support.

### Version 2.5

- Add external script template support
- Misc bug fixes

### Version 2.0

- Add support for Entity Framework Core 3.0
- Add provider support for PostgreSQL, MySQL and Sqlite
- Add View support

### Version 1.1

- Add alias to commands, can use `efg gen` for `efg generate` and `efg init` for `efg initialize`
- Fix bug where base class for Entity was placed in wrong location
- Fix misc sorting issue that caused needless source control changes
