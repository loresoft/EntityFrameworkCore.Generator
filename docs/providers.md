# Database Providers

Entity Framework Core Generator supports the following databases.  The database schema is read with [SchemaSaurus](https://github.com/loresoft/SchemaSaurus), so no Entity Framework Core provider is needed to run the tool.  The generated project still needs the Entity Framework Core provider package for your database.

| Database   | Provider value | Example Entity Framework Core package     |
| ---------- | -------------- | ----------------------------------------- |
| SQL Server | `SqlServer`    | `Microsoft.EntityFrameworkCore.SqlServer` |
| PostgreSQL | `PostgreSQL`   | `Npgsql.EntityFrameworkCore.PostgreSQL`   |
| MySQL      | `MySQL`        | `Pomelo.EntityFrameworkCore.MySql`        |
| SQLite     | `Sqlite`       | `Microsoft.EntityFrameworkCore.Sqlite`    |
| Oracle     | `Oracle`       | `Oracle.EntityFrameworkCore`              |

The default provider is `SqlServer`.

## Usage

The provider can be set on the command line or in the [configuration file](configuration.md).

Set on the command line

```Shell
efg generate -c "<ConnectionString>" -p <Provider>
```

Set in the configuration file

```YAML
database:
  connectionString: 'Data Source=(local);Initial Catalog=Tracker;Integrated Security=True'
  provider: SqlServer
```

## Connection String Examples

### SQL Server

```YAML
database:
  provider: SqlServer
  connectionString: 'Data Source=(local);Initial Catalog=Tracker;Integrated Security=True;TrustServerCertificate=True'
```

### PostgreSQL

```YAML
database:
  provider: PostgreSQL
  connectionString: 'Host=localhost;Database=Tracker;Username=<User>;Password=<Password>'
```

### MySQL

```YAML
database:
  provider: MySQL
  connectionString: 'Server=localhost;Database=Tracker;User ID=<User>;Password=<Password>'
```

### SQLite

```YAML
database:
  provider: Sqlite
  connectionString: 'Data Source=Tracker.db'
```

### Oracle

```YAML
database:
  provider: Oracle
  connectionString: 'User Id=<User>;Password=<Password>;Data Source=<Host>:<Port>/<ServiceName>'
```

The Oracle provider supports sequences and foreign keys.  Schema filtering, identity columns, temporal tables and change tracking are not supported by the current Oracle provider defaults.

!!! tip
    Avoid committing passwords to source control.  Store the connection string in the user secrets file instead.  See [Database Connection](connectionString.md).
