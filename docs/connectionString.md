# Database Connection

Entity Framework Core Generator can read the database connection string from the command line, the configuration file or the user secrets file.

## Resolution Order

The connection string is resolved in the following order.  The first value found is used.

1. The `-c <ConnectionString>` command line option
2. `database.connectionString` in the configuration file
3. The `database.connectionName` key in the user secrets file identified by `database.userSecretsId`

If no connection string is found, the `generate` command fails with `Could not find connection string.`

## Command Line

Pass the connection string with the `-c` option.  The command line value overrides all other connection strings.

```Shell
efg generate -c "Data Source=(local);Initial Catalog=Tracker;Integrated Security=True"
```

## Configuration File

The connection string can be stored in the configuration file under `database.connectionString`.

```YAML
database:
  connectionString: 'Data Source=(local);Initial Catalog=Tracker;Integrated Security=True'
```

!!! warning
    Use `database.connectionString` with caution.  Don't commit a database user name and password in clear text to source control.

## User Secrets

The connection string can be read from the .NET user secrets file.  User secrets are stored in your user profile, separate from the project tree, so they aren't checked into source control.  Each secrets file is identified by a user secrets ID.

The easiest way to store the connection string as a user secret is with the `initialize` command and the `--id` option.

```Shell
efg initialize -c "<ConnectionString>" --id "984ef0cf-2b22-4fd1-876d-e01499da4c1f"
```

This creates the configuration file if it doesn't exist, saves the connection string to the user secrets file, and sets `connectionName` and `userSecretsId` in the configuration file.  Any `connectionString` in the configuration file is removed, because it would take precedence over the user secret.  The connection name defaults to `ConnectionStrings:Generator` and can be changed with the `--name` option.

Once `userSecretsId` is set in the configuration file, later `efg initialize -c <ConnectionString>` runs update the user secret without needing `--id` again.

!!! note
    If no user secrets ID is passed with `--id` or set in the configuration file, `initialize` saves the connection string in plain text in the configuration file.

To configure how the user secrets file is read, set the following in the configuration file.

```YAML
database:
  connectionName: 'ConnectionStrings:Generator'
  userSecretsId: '984ef0cf-2b22-4fd1-876d-e01499da4c1f'
```

The connection string can also be stored with the `dotnet user-secrets` command.

```Shell
dotnet user-secrets set "ConnectionStrings:Generator" "Data Source=(local);Initial Catalog=Tracker;Integrated Security=True" --id "984ef0cf-2b22-4fd1-876d-e01499da4c1f"
```

The `userSecretsId` can be shared with your .NET project, so the application and the generator read the same secrets file.

```XML
<PropertyGroup>
  <UserSecretsId>984ef0cf-2b22-4fd1-876d-e01499da4c1f</UserSecretsId>
</PropertyGroup>
```

Read more about user secrets in the ASP.NET Core documentation: [Safe storage of app secrets in development](https://learn.microsoft.com/aspnet/core/security/app-secrets)
