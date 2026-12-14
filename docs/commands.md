# Command Line Reference

Entity Framework Core Generator has two commands, `initialize` and `generate`.

```Text
USAGE:
    efg [OPTIONS] <COMMAND>

OPTIONS:
    -h, --help       Prints help information
    -v, --version    Prints version information

COMMANDS:
    initialize    Create the configuration file and optionally set the connection string
    generate      Generate source code files from a database schema
```

## Initialize Command

The `initialize` command (alias `init`) creates the [configuration file](configuration.md) and optionally sets the [connection string](connectionString.md).  If the configuration file already exists, it is updated with the supplied options.

```Text
USAGE:
    efg initialize [OPTIONS]

OPTIONS:
    -h, --help                                     Prints help information
    -p, --provider <PROVIDER>                      Database provider to reverse engineer
    -c, --connection-string <CONNECTION_STRING>    Database connection string to reverse engineer
        --id <USER_SECRETS_ID>                     The user secret ID to use
        --name <CONNECTION_NAME>                   The user secret configuration name
    -d, --directory <DIRECTORY>                    The root working directory
    -f, --file <FILE>                              The options file name
```

| Option                      | Description                                                                                                                                                                                     |
| --------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `-p`, `--provider`          | The [database provider](providers.md): `SqlServer`, `PostgreSQL`, `MySQL`, `Sqlite` or `Oracle`.  Default: `SqlServer`                                                                          |
| `-c`, `--connection-string` | The database connection string.  Saved to the user secrets file when a user secrets ID is set, otherwise saved in the configuration file                                                        |
| `--id`                      | The user secrets identifier.  When set, or when the configuration file already has a `userSecretsId`, the connection string is saved to the user secrets file instead of the configuration file |
| `--name`                    | The configuration key used to store the connection string in the user secrets file.  Default: `ConnectionStrings:Generator`                                                                     |
| `-d`, `--directory`         | The directory where the configuration file is created.  Default: the current directory                                                                                                          |
| `-f`, `--file`              | The configuration file name.  Default: `generation.yml`                                                                                                                                         |

When a new configuration file is created, all optional templates (query extensions, models, validators and mappers) are enabled, nullable reference types and file-scoped namespaces are turned on, and the project namespace is set to the current directory name.

Examples

```Shell
# store the connection string in generation.yml
efg initialize -c "Data Source=(local);Initial Catalog=Tracker;Integrated Security=True"

# store the connection string in the user secrets file
efg initialize -c "Data Source=(local);Initial Catalog=Tracker;Integrated Security=True" --id "984ef0cf-2b22-4fd1-876d-e01499da4c1f"

# use the PostgreSQL provider
efg init -p PostgreSQL -c "Host=localhost;Database=Tracker;Username=postgres;Password=<Password>"
```

## Generate Command

The `generate` command (alias `gen`) creates source code files from a database schema.  Running the command without any options generates the source using the settings in the configuration file.  Options passed on the command line override values in the configuration file.

```Text
USAGE:
    efg generate [OPTIONS]

OPTIONS:
    -h, --help                                     Prints help information
    -p, --provider <PROVIDER>                      Database provider to reverse engineer
    -c, --connection-string <CONNECTION_STRING>    Database connection string to reverse engineer
        --extensions                               Include query extensions in generation
        --models                                   Include view models in generation
        --mapper                                   Include object mapper in generation
        --validator                                Include model validation in generation
    -d, --directory <DIRECTORY>                    The root working directory
    -f, --file <FILE>                              The options file name
```

| Option                      | Description                                                                                       |
| --------------------------- | ------------------------------------------------------------------------------------------------- |
| `-p`, `--provider`          | Overrides `database.provider`                                                                     |
| `-c`, `--connection-string` | Overrides the connection string from the configuration file and user secrets                      |
| `--extensions`              | Enables the [query extensions](ef/extensions.md) template, `data.query.generate`                  |
| `--models`                  | Enables the [read](md/read.md), [create](md/create.md) and [update](md/update.md) model templates |
| `--mapper`                  | Enables the [object mapper](md/mapper.md) template, `model.mapper.generate`                       |
| `--validator`               | Enables the [validation](md/validation.md) template, `model.validator.generate`                   |
| `-d`, `--directory`         | The directory to load the configuration file from.  Default: the current directory                |
| `-f`, `--file`              | The configuration file name.  Default: `generation.yml`                                           |

Relative paths in the configuration file, such as `project.directory` and script `templatePath`, are resolved from the current directory, not from `--directory`.  Run `efg generate` from the directory that contains `generation.yml` to avoid surprises.

The mapper and validator templates are generated from the view models, so they also require `--models` or model generation enabled in the configuration file.

Examples

```Shell
# generate using generation.yml in the current directory
efg generate

# generate using a different configuration file
efg gen -f tracker.yml

# enable query extensions and view models for this run
efg generate --extensions --models
```
