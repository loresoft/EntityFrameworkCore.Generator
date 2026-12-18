using FluentMigrator.Runner;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Npgsql;

namespace Tracker.PostgreSQL.Database;

public static class Program
{
    static int Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory,
            EnvironmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
        });

        var connectionString = builder.Configuration.GetConnectionString("Tracker");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.Error.WriteLine("Connection string 'Tracker' was not found.");
            return 1;
        }

        builder.Logging.ClearProviders();
        builder.Logging.AddFluentMigratorConsole();

        builder.Services
            .AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddPostgres()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(Program).Assembly).For.All()
            );

        using var host = builder.Build();

        try
        {
            EnsureDatabase(connectionString);

            using var scope = host.Services.CreateScope();

            var migrationRunner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
            migrationRunner.MigrateUp();

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Exception: '{ex}'");
            return 1;
        }
    }

    private static void EnsureDatabase(string connectionString)
    {
        var connectionBuilder = new NpgsqlConnectionStringBuilder(connectionString);
        var databaseName = connectionBuilder.Database;
        if (string.IsNullOrWhiteSpace(databaseName))
            throw new InvalidOperationException("Connection string does not specify a database.");

        // connect to postgres database to create target database if it doesn't exist
        connectionBuilder.Database = "postgres";

        using var connection = new NpgsqlConnection(connectionBuilder.ConnectionString);
        connection.Open();

        using var existsCommand = connection.CreateCommand();
        existsCommand.CommandText = "SELECT 1 FROM pg_database WHERE datname = @DatabaseName";
        existsCommand.Parameters.AddWithValue("DatabaseName", databaseName);

        if (existsCommand.ExecuteScalar() != null)
            return;

        // CREATE DATABASE doesn't support parameters, quote the identifier instead
        using var createCommand = connection.CreateCommand();
        createCommand.CommandText = $"CREATE DATABASE \"{databaseName.Replace("\"", "\"\"")}\"";
        createCommand.ExecuteNonQuery();
    }
}
