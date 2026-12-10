# Quick Start

This guide walks through installing the tool, creating a configuration file and generating an Entity Framework Core model from an existing database.

## 1. Install the Tool

```Shell
dotnet tool install --global EntityFrameworkCore.Generator
```

After the tool is installed, the `efg` command is available.  Run `efg --help` for command line options.

## 2. Create the Configuration File

From the root directory of the project that will contain the generated code, run the `initialize` command.

```Shell
efg initialize -c "<ConnectionString>" -p <Provider>
```

Replace `<ConnectionString>` with a valid database connection string and `<Provider>` with one of `SqlServer`, `PostgreSQL`, `MySQL`, `Sqlite` or `Oracle`.  The provider defaults to `SqlServer`.

This creates a `generation.yml` [configuration file](configuration.md) in the current directory with the following defaults

- the project namespace is set to the current directory name
- nullable reference types and file-scoped namespaces are enabled
- query extensions, read/create/update models, validators and object mappers are enabled

!!! warning
    Unless a user secrets ID is set, the connection string is saved in plain text in `generation.yml`.  To keep it out of source control, store it in the user secrets file instead.  See [Database Connection](connectionString.md).

    ```Shell
    efg initialize -c "<ConnectionString>" -p <Provider> --id <UserSecretsId>
    ```

Review `generation.yml` and adjust namespaces, directories and the templates you want to generate.

## 3. Generate the Source Files

Run the `generate` command in the directory that contains `generation.yml`.

```Shell
efg generate
```

With the configuration created by `initialize`, the following files are generated, where `{Context}` is the database name followed by `Context` and `{Entity}` is created for each table or view.

```Text
Data/
  {Context}.cs                              DbContext with a DbSet for each entity
  Entities/{Entity}.cs                      entity class for each table or view
  Mapping/{Entity}Map.cs                    fluent mapping configuration
  Queries/{Entity}Extensions.cs             query extension methods
Domain/
  IMapper.cs                                object mapper interface
  Models/{Entity}ReadModel.cs               read view model
  Models/{Entity}CreateModel.cs             create view model
  Models/{Entity}UpdateModel.cs             update view model
  Validation/{Model}Validator.cs            FluentValidation validators
  Mapping/{Source}To{Destination}Mapper.cs  object mappers
```

Most of the names and locations can be customized in the [configuration file](configuration.md).

## 4. Add Package References

The generated code needs the following packages in the project that contains it

- The Entity Framework Core provider for your database, for example `Microsoft.EntityFrameworkCore.SqlServer`
- `FluentValidation` when validators are generated

Object mappers don't need a package.

If `project.nullable` is `true`, enable nullable reference types in the project as well.

## 5. Regenerate After Database Changes

When the database schema changes, run `efg generate` again.  Only the generated regions of existing files are replaced, so code you add outside those regions is preserved, as are entity and property renames.  See [Regeneration](regeneration.md) for details.
