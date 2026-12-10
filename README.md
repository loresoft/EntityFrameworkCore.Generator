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
- Optional FluentValidation validators and dependency-free object mappers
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
  {Context}.cs                              DbContext with a DbSet for each entity
  Entities/{Entity}.cs                      entity class for each table or view
  Mapping/{Entity}Map.cs                    fluent mapping configuration
  Queries/{Entity}Extensions.cs             query extension methods
Domain/
  Models/{Entity}ReadModel.cs               read view model
  Models/{Entity}CreateModel.cs             create view model
  Models/{Entity}UpdateModel.cs             update view model
  Validation/{Model}Validator.cs            FluentValidation validators
  Mapping/IMapper.cs                        object mapper interface
  Mapping/{Source}To{Destination}Mapper.cs  object mappers
```

## Regeneration

Entity Framework Core Generator supports safe regeneration via region replacement and source code parsing.  A typical project goes through many database changes.  Being able to regenerate the entities and related files is a huge time saver.

### Region Replacement

All the templates output regions on first generation.  On future regeneration, only the regions are replaced.  This keeps any other changes you've made to the source file.

Example of a generated entity class

```C#
public class Status
{
    public Status()
    {
        #region Generated Constructor
        Tasks = new List<Task>();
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

### Version 10.x

Breaking changes

- The object mapper template generates plain C# mappers instead of AutoMapper profiles.  Generated projects no longer need a mapping package.
  - a generated `IMapper<TSource, TDestination>` interface is written once, and each source and destination pair gets its own `internal sealed` mapper class in its own file, instead of one profile per entity
  - the default mapper name is now `{Mapper.Source}To{Mapper.Destination}Mapper`
  - the mapper `baseClass` option is no longer used
  - Scrutor and other assembly scanners skip internal classes by default; use `AddClasses(publicOnly: false)` or register with Injectio attributes
  - see [Migrating from AutoMapper](https://efg.loresoft.com/md/mapper/#migrating-from-automapper)
- Generated classes are no longer `partial`.  This applies to the `DbContext`, entity, mapping, query extension, model, validator and mapper classes.  Code that extends a generated class in a separate partial file must move into the generated file, outside the generated regions.  Existing files keep `partial` until they are recreated.
- Script templates: `Entity.MapperClass` and `Entity.MapperNamespace` are replaced by `Entity.Mappers`.  `Entity.EntityBaseClass`, `Entity.MapperBaseClass`, `EntityContext.ContextBaseClass`, `Model.ModelBaseClass`, `Model.ModelAttributes`, `Model.ModelHeader` and `Model.ValidatorBaseClass` are removed; read the settings from `GeneratorOptions`, or `ModelOptions` in model scripts, instead.
- New files are written with fewer `using` directives.  Projects with implicit usings turned off may need to add usings to code they write outside the generated regions.

Changes

- mappers copy properties in `Generated Mappings` and `Generated Projections` regions, which are updated on regeneration
- `ProjectTo` uses a static `Projection` expression, so the expression tree is built once and reused
- mappers include comments after the generated regions showing how to add custom mappings, such as denormalizing a related entity
- add mapper `modelNamespace` and `modelDirectory` options to write model to model mappers to a shared project, such as one used by Blazor WebAssembly, while entity mappers stay with the entities
- add mapper `interfaceNamespace` and `interfaceDirectory` options for the `IMapper` interface.  Default: `{Project.Namespace}.Domain` and `{Project.Directory}\Domain`
- add `{Mapper.Source}` and `{Mapper.Destination}` variables
- mapper files write all `using` directives before the namespace and use full names for entity classes, so entities named like `System` types, such as `Task`, don't conflict
- remove unused `using` directives from the `DbContext`, mapping, query extension, validator and mapper templates; `System` and `System.Collections.Generic` are imported only when a `baseClass` or `attributes` option needs them
- entity collection navigations are initialized with `List<T>` instead of `HashSet<T>`.  `HashSet<T>` used the entity's own equality, so it could drop new entities when `Equals` was overridden.  The `Generated Constructor` region is updated on regeneration.
- the `baseClass`, `attributes`, `header` and `directory` options are evaluated for the current entity, model or mapper, so variables such as `{Entity.KeyType}` and `{Model.Name}` can be used in them
- expose `ModelOptions` to model script templates
- `initialize` saves the connection string to user secrets when a user secrets id is passed in or already in the configuration file, and no longer also writes it to the configuration file, where it would take precedence over user secrets
- add the `Tracker.Split.Core` and `Tracker.Split.Shared` sample, with entities and models in separate projects

### Version 9.x

- add support for .NET 11 and Entity Framework Core 11
- the tool targets .NET 10 and .NET 11; .NET 8 is no longer supported
- add `typeMapping` `propertyMapping` and `propertyMappingAnnotation` to generate `PrimitiveCollection`, `ComplexProperty` and `ComplexCollection` JSON column mappings (9.2)
- add `{Entity.KeyType}` variable with the entity's primary key type, a tuple for composite keys (9.3)
- generated validators use `NotNull()` instead of `NotEmpty()` for required strings (9.3)

### Version 8.x

- add support for .NET 10 while continuing to target .NET 8
- update generated Entity Framework dependencies for Entity Framework Core 10
- load database schema metadata from [SchemaSaurus](https://github.com/loresoft/SchemaSaurus) instead of Entity Framework Core Design
- remove direct Entity Framework Core dependencies from the tool; Entity Framework Core packages are only needed by generated projects
- add Oracle database provider support
- add entity `typeMapping` configuration for mapping native database types to generated .NET types
- generated projects may need matching current Entity Framework Core and provider package versions

### Version 7.x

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
