using System.Reflection;

using EntityFrameworkCore.Generator.Serialization;

using Microsoft.Extensions.Logging.Abstractions;

using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace EntityFrameworkCore.Generator.Core.Tests;

public class OptionsTests
{
    private readonly ITestOutputHelper _output;

    public OptionsTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void SaveDefault()
    {
        var generatorOptions = new GeneratorModel();
        // set user secret values
        generatorOptions.Database.UserSecretsId = Guid.NewGuid().ToString();
        generatorOptions.Database.ConnectionName = "ConnectionStrings:Generator";

        // default all to generate
        generatorOptions.Data.Query.Generate = true;
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Model.Create.Generate = true;
        generatorOptions.Model.Update.Generate = true;
        generatorOptions.Model.Validator.Generate = true;
        generatorOptions.Model.Mapper.Generate = true;

        var serializer = new SerializerBuilder()
            .ConfigureDefaultValuesHandling(DefaultValuesHandling.OmitDefaults)
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        var yaml = serializer.Serialize(generatorOptions);


        _output.WriteLine(yaml);
    }

    [Fact]
    public void Load()
    {
        var serializer = new ConfigurationSerializer(NullLogger<ConfigurationSerializer>.Instance);

        var resourcePath = "EntityFrameworkCore.Generator.Core.Tests.Options.full.yaml";
        var assembly = Assembly.GetExecutingAssembly();

        using var stream = assembly.GetManifestResourceStream(resourcePath);
        Assert.NotNull(stream);

        using var reader = new StreamReader(stream);

        var options = serializer.Load(reader);
        Assert.NotNull(options);
    }

    [Fact]
    public void LoadTypeMapping()
    {
        const string yaml =
            """
            data:
              entity:
                typeMapping:
                  - nativeType: geometry
                    systemType: NetTopologySuite.Geometries.Geometry
                  - nativeType: dbo.StringList
                    systemType: List<string?>
            """;

        var serializer = new ConfigurationSerializer(NullLogger<ConfigurationSerializer>.Instance);
        using var reader = new StringReader(yaml);

        var model = serializer.Load(reader);

        Assert.NotNull(model);
        Assert.NotNull(model.Data.Entity.TypeMapping);
        Assert.Equal(2, model.Data.Entity.TypeMapping.Count);

        var options = OptionMapper.Map(model);

        Assert.Equal(2, options.Data.Entity.TypeMapping.Count);
        Assert.Equal("geometry", options.Data.Entity.TypeMapping[0].NativeType);
        Assert.Equal("NetTopologySuite.Geometries.Geometry", options.Data.Entity.TypeMapping[0].SystemType);
        Assert.Equal("dbo.StringList", options.Data.Entity.TypeMapping[1].NativeType);
        Assert.Equal("List<string?>", options.Data.Entity.TypeMapping[1].SystemType);
    }

    [Fact]
    public void LoadMapperModelOptions()
    {
        const string yaml =
            """
            model:
              mapper:
                generate: true
                modelNamespace: Tracker.Shared.Mapping
                modelDirectory: ..\Tracker.Shared\Mapping
                interfaceNamespace: Tracker.Shared.Mapping
                interfaceDirectory: ..\Tracker.Shared\Mapping
            """;

        var serializer = new ConfigurationSerializer(NullLogger<ConfigurationSerializer>.Instance);
        using var reader = new StringReader(yaml);

        var model = serializer.Load(reader);

        Assert.NotNull(model);

        var options = OptionMapper.Map(model);

        Assert.Equal("Tracker.Shared.Mapping", options.Model.Mapper.ModelNamespace);
        Assert.Equal(@"..\Tracker.Shared\Mapping", options.Model.Mapper.ModelDirectory);
        Assert.Equal("Tracker.Shared.Mapping", options.Model.Mapper.InterfaceNamespace);
        Assert.Equal(@"..\Tracker.Shared\Mapping", options.Model.Mapper.InterfaceDirectory);
    }

    [Fact]
    public void LoadSystemTypeAnnotation()
    {
        const string yaml =
            """
            data:
              entity:
                systemTypeAnnotation: Custom:SystemType
            """;

        var serializer = new ConfigurationSerializer(NullLogger<ConfigurationSerializer>.Instance);
        using var reader = new StringReader(yaml);

        var model = serializer.Load(reader);

        Assert.NotNull(model);
        Assert.Equal("Custom:SystemType", model.Data.Entity.SystemTypeAnnotation);

        var options = OptionMapper.Map(model);

        Assert.Equal("Custom:SystemType", options.Data.Entity.SystemTypeAnnotation);
    }

    [Fact]
    public void LoadTypeMappingPropertyMapping()
    {
        const string yaml =
            """
            data:
              entity:
                propertyMappingAnnotation: Custom:PropertyMapping
                typeMapping:
                  - nativeType: geometry
                    systemType: NetTopologySuite.Geometries.Geometry
                  - nativeType: json
                    systemType: List<string>
                    propertyMapping: PrimitiveCollection
            """;

        var serializer = new ConfigurationSerializer(NullLogger<ConfigurationSerializer>.Instance);
        using var reader = new StringReader(yaml);

        var model = serializer.Load(reader);

        Assert.NotNull(model);
        Assert.Equal("Custom:PropertyMapping", model.Data.Entity.PropertyMappingAnnotation);

        var options = OptionMapper.Map(model);

        Assert.Equal("Custom:PropertyMapping", options.Data.Entity.PropertyMappingAnnotation);
        Assert.Equal(2, options.Data.Entity.TypeMapping.Count);
        Assert.Equal(Options.PropertyMapping.Property, options.Data.Entity.TypeMapping[0].PropertyMapping);
        Assert.Equal(Options.PropertyMapping.PrimitiveCollection, options.Data.Entity.TypeMapping[1].PropertyMapping);
    }

    [Fact]
    public void DefaultPropertyMappingAnnotation()
    {
        var options = OptionMapper.Map(new GeneratorModel());

        Assert.Equal("Generator:PropertyMapping", options.Data.Entity.PropertyMappingAnnotation);
    }

    [Fact]
    public void DefaultProjectOptionsWithoutConfiguration()
    {
        var options = OptionMapper.Map(new GeneratorModel());
        options.Database.Name = "Tracker";

        Assert.Equal("Tracker", options.Project.Namespace);
        Assert.Equal("Tracker.Data.Entities", options.Data.Entity.Namespace);

        Assert.StartsWith(@".\", options.Data.Context.Directory);
        Assert.StartsWith(@".\", options.Data.Entity.Directory);
    }

}
