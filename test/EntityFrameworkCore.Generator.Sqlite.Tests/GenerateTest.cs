using System.Diagnostics;

using EntityFrameworkCore.Generator.Sqlite.Tests.Fixtures;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Spectre.Console.Cli;

namespace EntityFrameworkCore.Generator.Sqlite.Tests;

public class GenerateTest : DatabaseTestBase
{
    private readonly DatabaseFixture _databaseFixture;

    public GenerateTest(DatabaseFixture databaseFixture)
        : base(databaseFixture)
    {
        _databaseFixture = databaseFixture;
    }

    [Fact]
    public async Task GenerateCommandGeneratesExpectedFiles()
    {
        var services = Services;

        Assert.False(string.IsNullOrWhiteSpace(_databaseFixture.ConnectionString));

        var solutionDirectory = GetSolutionDirectory();
        var testResultsDirectory = Path.Combine(solutionDirectory, "TestResults", "Sqlite");
        var outputDirectory = Path.Combine(testResultsDirectory, "GenerateCommand");

        PrepareDirectory(outputDirectory);

        var optionsFile = PrepareOptionsFile(solutionDirectory, outputDirectory);

        await using var serviceProvider = CreateServiceProvider();
        var app = CreateCommandApp(serviceProvider);

        // generate the code
        var exitCode = await app.RunAsync([
            "generate",
            "--directory", solutionDirectory,
            "--file", Path.GetRelativePath(solutionDirectory, optionsFile),
            "--connection-string", _databaseFixture.ConnectionString
        ], TestContext.CancellationToken);

        Assert.Equal(0, exitCode);

        // compile the generated code to ensure it is valid
        var projectFile = CreateProjectFile(outputDirectory);
        await CompileProjectAsync(projectFile, TestContext.CancellationToken);
    }

    [Fact]
    public async Task GenerateCommandSeparatesSharedProject()
    {
        // start the fixture host so the connection string is set and the database is created
        var services = Services;

        Assert.False(string.IsNullOrWhiteSpace(_databaseFixture.ConnectionString));

        var solutionDirectory = GetSolutionDirectory();
        var testResultsDirectory = Path.Combine(solutionDirectory, "TestResults", "Sqlite");
        var outputDirectory = Path.Combine(testResultsDirectory, "GenerateShared");
        var coreDirectory = Path.Combine(outputDirectory, "Core");
        var sharedDirectory = Path.Combine(outputDirectory, "Shared");

        PrepareDirectory(outputDirectory);
        Directory.CreateDirectory(coreDirectory);
        Directory.CreateDirectory(sharedDirectory);

        // models, validators, model to model mappers and the mapper interface go to the shared project
        var optionsFile = PrepareOptionsFile(solutionDirectory, coreDirectory, yaml => yaml
            .Replace(
                "    namespace: '{Project.Namespace}.Domain.Models'\n    directory: '{Project.Directory}\\Domain\\{Entity.Name}\\Models'",
                "    namespace: 'GeneratedProject.Shared.Models'\n    directory: '{Project.Directory}\\..\\Shared\\{Entity.Name}\\Models'",
                StringComparison.Ordinal)
            .Replace(
                "    namespace: '{Project.Namespace}.Domain.Validation'\n    directory: '{Project.Directory}\\Domain\\{Entity.Name}\\Validation'",
                "    namespace: 'GeneratedProject.Shared.Validation'\n    directory: '{Project.Directory}\\..\\Shared\\{Entity.Name}\\Validation'",
                StringComparison.Ordinal)
            .Replace(
                "    directory: '{Project.Directory}\\Domain\\{Entity.Name}\\Mapping'",
                "    directory: '{Project.Directory}\\Domain\\{Entity.Name}\\Mapping'\n" +
                "    modelNamespace: 'GeneratedProject.Shared.Mapping'\n" +
                "    modelDirectory: '{Project.Directory}\\..\\Shared\\{Entity.Name}\\Mapping'\n" +
                "    interfaceNamespace: 'GeneratedProject.Shared.Mapping'\n" +
                "    interfaceDirectory: '{Project.Directory}\\..\\Shared\\Mapping'",
                StringComparison.Ordinal));

        Assert.Contains("modelNamespace: 'GeneratedProject.Shared.Mapping'", File.ReadAllText(optionsFile));
        Assert.Contains("'GeneratedProject.Shared.Models'", File.ReadAllText(optionsFile));
        Assert.Contains("'GeneratedProject.Shared.Validation'", File.ReadAllText(optionsFile));

        await using var serviceProvider = CreateServiceProvider();
        var app = CreateCommandApp(serviceProvider);

        var exitCode = await app.RunAsync([
            "generate",
            "--directory", solutionDirectory,
            "--file", Path.GetRelativePath(solutionDirectory, optionsFile),
            "--connection-string", _databaseFixture.ConnectionString
        ], TestContext.CancellationToken);

        Assert.Equal(0, exitCode);

        var sharedMappers = Directory.GetFiles(sharedDirectory, "*Mapper.cs", SearchOption.AllDirectories);
        var coreMappers = Directory.GetFiles(coreDirectory, "*Mapper.cs", SearchOption.AllDirectories);

        Assert.NotEmpty(sharedMappers);
        Assert.NotEmpty(coreMappers);
        Assert.True(File.Exists(Path.Combine(sharedDirectory, "Mapping", "IMapper.cs")));

        // the shared project can't reference the entities
        Assert.All(sharedMappers, file => Assert.DoesNotContain("GeneratedProject.Core", File.ReadAllText(file)));

        // the shared project compiles without Entity Framework Core, as in a Blazor WebAssembly client
        var sharedProject = Path.Combine(sharedDirectory, "GeneratedProject.Shared.csproj");
        File.WriteAllText(sharedProject, """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net11.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="FluentValidation" />
                <PackageReference Include="NetTopologySuite" />
              </ItemGroup>
            </Project>
            """);

        await CompileProjectAsync(sharedProject, TestContext.CancellationToken);

        var coreProject = Path.Combine(coreDirectory, "GeneratedProject.Core.csproj");
        File.WriteAllText(coreProject, """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net11.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" />
                <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite.NetTopologySuite" />
              </ItemGroup>
              <ItemGroup>
                <ProjectReference Include="..\Shared\GeneratedProject.Shared.csproj" />
              </ItemGroup>
            </Project>
            """);

        await CompileProjectAsync(coreProject, TestContext.CancellationToken);
    }

    private static ServiceProvider CreateServiceProvider()
    {
        var services = new ServiceCollection();

        services
            .AddLogging(builder => builder.SetMinimumLevel(LogLevel.Trace))
            .AddTransient<IConfigurationSerializer, ConfigurationSerializer>()
            .AddTransient<ICodeGenerator, CodeGenerator>()
            .AddTransient<GenerateCommand>();

        return services.BuildServiceProvider();
    }

    private static CommandApp CreateCommandApp(IServiceProvider serviceProvider)
    {
        var app = new CommandApp(new TypeRegistrar(serviceProvider));
        app.Configure(config => config.AddCommand<GenerateCommand>("generate"));

        return app;
    }

    private static void PrepareDirectory(string directory)
    {
        if (Directory.Exists(directory))
            Directory.Delete(directory, true);

        Directory.CreateDirectory(directory);
    }

    private static string PrepareOptionsFile(string solutionDirectory, string outputDirectory, Func<string, string>? configure = null)
    {
        var sourceFile = Path.Combine(
            solutionDirectory,
            "test",
            "EntityFrameworkCore.Generator.Sqlite.Tests",
            ConfigurationSerializer.OptionsFileName);
        var targetFile = Path.Combine(outputDirectory, ConfigurationSerializer.OptionsFileName);

        var yaml = File.ReadAllText(sourceFile)
            .Replace("  directory: .\\", $"  directory: '{outputDirectory.Replace("'", "''")}'", StringComparison.Ordinal);

        // normalize line endings so configure can match multi-line text
        yaml = yaml.ReplaceLineEndings("\n");

        if (configure != null)
            yaml = configure(yaml);

        File.WriteAllText(targetFile, yaml);

        return targetFile;
    }

    private static string CreateProjectFile(string outputDirectory)
    {
        var projectFile = Path.Combine(outputDirectory, "GeneratedProject.Core.csproj");
        var project = """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net11.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="FluentValidation" />
                <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" />
                <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite.NetTopologySuite" />
              </ItemGroup>
            </Project>
            """;

        File.WriteAllText(projectFile, project);
        return projectFile;
    }

    private static async Task CompileProjectAsync(string projectFile, CancellationToken cancellationToken)
    {
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            ArgumentList = { "build", projectFile },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        process.Start();

        var standardOutput = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var standardError = process.StandardError.ReadToEndAsync(cancellationToken);

        await process.WaitForExitAsync(cancellationToken);

        Assert.True(process.ExitCode == 0, string.Concat(await standardOutput, await standardError));
    }

    private static string GetSolutionDirectory([System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "")
    {
        var directory = new DirectoryInfo(Path.GetDirectoryName(sourceFilePath)!);

        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "EntityFrameworkCore.Generator.slnx")))
                return directory.FullName;

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not find the solution directory.");
    }
}
