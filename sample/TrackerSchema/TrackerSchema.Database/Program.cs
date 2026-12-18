using FluentMigrator.Runner;

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TrackerSchema.Database;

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

        var connectionString = builder.Configuration.GetConnectionString("TrackerSchema");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.Error.WriteLine("Connection string 'TrackerSchema' was not found.");
            return 1;
        }

        builder.Logging.ClearProviders();
        builder.Logging.AddFluentMigratorConsole();

        builder.Services
            .AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddSqlServer()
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
        var connectionBuilder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = connectionBuilder.InitialCatalog;

        // connect to master database to create target database if it doesn't exist
        connectionBuilder.InitialCatalog = "master";

        using var connection = new SqlConnection(connectionBuilder.ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            IF DB_ID(@DatabaseName) IS NULL
            BEGIN
                DECLARE @Sql nvarchar(max) = N'CREATE DATABASE ' + QUOTENAME(@DatabaseName);
                EXEC sys.sp_executesql @Sql;
            END;
            """;
        command.Parameters.AddWithValue("@DatabaseName", databaseName);

        command.ExecuteNonQuery();
    }
}
