using EntityFrameworkCore.Generator.Extensions;
using EntityFrameworkCore.Generator.Options;

using Microsoft.Extensions.Logging;

using Spectre.Console.Cli;

namespace EntityFrameworkCore.Generator;

public partial class InitializeCommand : AsyncCommand<InitializeSettings>
{
    private readonly ILogger<InitializeCommand> _logger;
    private readonly IConfigurationSerializer _serializer;

    public InitializeCommand(ILogger<InitializeCommand> logger, IConfigurationSerializer serializer)
    {
        _logger = logger;
        _serializer = serializer;
    }

    public override Task<int> ExecuteAsync(CommandContext context, InitializeSettings settings, CancellationToken cancellationToken)
    {
        try
        {
            var workingDirectory = settings.WorkingDirectory ?? Environment.CurrentDirectory;

            if (!Directory.Exists(workingDirectory))
            {
                LogCreatingDirectory(_logger, workingDirectory);
                Directory.CreateDirectory(workingDirectory);
            }

            var optionsFile = settings.OptionsFile ?? ConfigurationSerializer.OptionsFileName;

            Serialization.GeneratorModel? options = null;

            if (_serializer.Exists(workingDirectory, optionsFile))
                options = _serializer.Load(workingDirectory, optionsFile);

            if (options == null)
                options = CreateOptionsFile(optionsFile);

            if (settings.UserSecretsId.HasValue())
                options.Database.UserSecretsId = settings.UserSecretsId;

            if (settings.ConnectionName.HasValue())
                options.Database.ConnectionName = settings.ConnectionName;

            if (settings.Provider.HasValue)
                options.Database.Provider = settings.Provider.Value;

            if (settings.ConnectionString.HasValue())
            {
                // use the user secrets file when an id is passed in or already configured
                if (options.Database.UserSecretsId.HasValue())
                    options = CreateUserSecret(options, settings.ConnectionString);
                else
                    options.Database.ConnectionString = settings.ConnectionString;
            }

            _serializer.Save(options, workingDirectory, optionsFile);

            return Task.FromResult(0);
        }
        catch (Exception ex)
        {
            LogCommandFailed(_logger, ex, ex.Message);
            return Task.FromResult(1);
        }
    }

    private Serialization.GeneratorModel CreateUserSecret(Serialization.GeneratorModel options, string connectionString)
    {
        if (options.Database.UserSecretsId.IsNullOrWhiteSpace())
            options.Database.UserSecretsId = Guid.NewGuid().ToString();

        if (options.Database.ConnectionName.IsNullOrWhiteSpace())
            options.Database.ConnectionName = "ConnectionStrings:Generator";

        // a connection string in the configuration file takes precedence over user secrets
        options.Database.ConnectionString = null;

        LogAddingConnectionStringToUserSecretsFile(_logger);

        // save connection string to user secrets file
        var secretsStore = new SecretsStore(options.Database.UserSecretsId);
        secretsStore.Set(options.Database.ConnectionName, connectionString);
        secretsStore.Save();

        return options;
    }

    private Serialization.GeneratorModel CreateOptionsFile(string optionsFile)
    {
        var options = new Serialization.GeneratorModel();

        options.Project.Namespace = Directory.CreateDirectory(Environment.CurrentDirectory).Name ?? "Project.Core";
        options.Project.Directory = ".\\";
        options.Project.Nullable = true;
        options.Project.FileScopedNamespace = true;

        options.Data.Mapping.RowVersion = RowVersionMapping.Long;

        // default all to generate
        options.Data.Query.Generate = true;
        options.Model.Read.Generate = true;
        options.Model.Create.Generate = true;
        options.Model.Update.Generate = true;
        options.Model.Validator.Generate = true;
        options.Model.Mapper.Generate = true;

        LogCreatingOptionsFile(_logger, optionsFile);

        return options;
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Trace, Message = "Creating directory: {directory}")]
    private static partial void LogCreatingDirectory(ILogger logger, string directory);

    [LoggerMessage(EventId = 2, Level = LogLevel.Error, Message = "{errorMessage}")]
    private static partial void LogCommandFailed(ILogger logger, Exception exception, string errorMessage);

    [LoggerMessage(EventId = 3, Level = LogLevel.Information, Message = "Adding Connection String to User Secrets file")]
    private static partial void LogAddingConnectionStringToUserSecretsFile(ILogger logger);

    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "Creating options file: {optionsFile}")]
    private static partial void LogCreatingOptionsFile(ILogger logger, string optionsFile);
}
