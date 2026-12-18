using System.Text;

using FluentMigrator.Runner;

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FluentCommand.SqlServer.Tests;

public class DatabaseFixture : IDisposable
{
    private readonly StringBuilder _buffer;
    private readonly StringWriter _logger;

    public DatabaseFixture()
    {
        _buffer = new StringBuilder();
        _logger = new StringWriter(_buffer);

        ResolveConnectionString();

        CreateDatabase();
    }


    public string? ConnectionString { get; set; }

    public string ConnectionName { get; set; } = "Tracker";


    private void CreateDatabase()
    {
        if (string.IsNullOrWhiteSpace(ConnectionString))
            throw new InvalidOperationException($"Connection string '{ConnectionName}' was not found.");

        var services = new ServiceCollection()
            .AddLogging(builder => builder.AddProvider(new BufferLoggerProvider(_logger)))
            .AddFluentMigratorCore()
            .ConfigureRunner(runner => runner
                .AddSqlServer()
                .WithGlobalConnectionString(ConnectionString)
                .ScanIn(typeof(DatabaseFixture).Assembly).For.All()
            );

        using var serviceProvider = services.BuildServiceProvider(false);
        using var scope = serviceProvider.CreateScope();

        try
        {
            EnsureDatabase(ConnectionString);

            var migrationRunner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
            migrationRunner.MigrateUp();
        }
        catch (Exception ex)
        {
            _logger.WriteLine($"Exception: '{ex}'");
            throw;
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

    private void ResolveConnectionString()
    {
        var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Test";
        var builder = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"appsettings.{environmentName}.json", true)
            .AddEnvironmentVariables();

        var configuration = builder.Build();

        ConnectionString = configuration.GetConnectionString(ConnectionName);
    }


    public void Report(ITestOutputHelper output)
    {
        if (_buffer.Length == 0)
            return;

        _logger.Flush();
        output.WriteLine(_logger.ToString());

        // reset logger
        _buffer.Clear();
    }

    public void Dispose()
    {

    }


    // captures migration output so it can be reported to the test output
    private sealed class BufferLoggerProvider(TextWriter writer) : ILoggerProvider, ILogger
    {
        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var level = logLevel switch
            {
                LogLevel.Trace => "TRACE",
                LogLevel.Debug => "DEBUG",
                LogLevel.Information => "INFO",
                LogLevel.Warning => "WARN",
                _ => "ERROR",
            };

            writer.Write($"{level} : ");
            writer.WriteLine(formatter(state, exception));

            if (exception != null)
                writer.WriteLine(exception.ToString());
        }

        public void Dispose()
        {

        }
    }
}
