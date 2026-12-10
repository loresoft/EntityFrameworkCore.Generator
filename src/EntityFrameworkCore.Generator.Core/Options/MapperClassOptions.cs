using EntityFrameworkCore.Generator.Extensions;
using EntityFrameworkCore.Generator.Metadata.Generation;

namespace EntityFrameworkCore.Generator.Options;

/// <summary>
/// View model mapper class options
/// </summary>
/// <seealso cref="EntityFrameworkCore.Generator.Options.ClassOptionsBase" />
public class MapperClassOptions : ClassOptionsBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MapperClassOptions"/> class.
    /// </summary>
    public MapperClassOptions(VariableDictionary variables, string? prefix)
        : base(variables, AppendPrefix(prefix, "Mapper"))
    {
        Generate = false;
        Namespace = "{Project.Namespace}.Domain.Mapping";
        Directory = @"{Project.Directory}\Domain\Mapping";

        Name = "{Mapper.Source}To{Mapper.Destination}Mapper";

        InterfaceNamespace = "{Project.Namespace}.Domain";
        InterfaceDirectory = @"{Project.Directory}\Domain";
    }

    /// <summary>
    /// Gets or sets a value indicating whether this option is generated.
    /// </summary>
    /// <value>
    ///   <c>true</c> to generate; otherwise, <c>false</c>.
    /// </value>
    public bool Generate { get; set; }

    /// <summary>
    /// Gets or sets the namespace of the model to model mapper classes.  When not set, <see cref="ClassOptionsBase.Namespace"/> is used.
    /// </summary>
    /// <remarks>
    /// Model to model mappers don't depend on the entity classes, so they can be written to a project shared with clients, such as Blazor WebAssembly.
    /// </remarks>
    /// <value>
    /// The namespace of the model to model mapper classes.
    /// </value>
    public string? ModelNamespace
    {
        get => GetProperty();
        set => SetProperty(value);
    }

    /// <summary>
    /// Gets or sets the output directory of the model to model mapper classes.  When not set, <see cref="ClassOptionsBase.Directory"/> is used.
    /// </summary>
    /// <value>
    /// The output directory of the model to model mapper classes.
    /// </value>
    public string? ModelDirectory
    {
        get => GetProperty();
        set => SetProperty(value);
    }

    /// <summary>
    /// Gets the namespace for a mapper of the specified type.
    /// </summary>
    public string? GetNamespace(MapperType mapperType)
    {
        var modelNamespace = ModelNamespace;
        return mapperType == MapperType.Model && modelNamespace.HasValue()
            ? modelNamespace
            : Namespace;
    }

    /// <summary>
    /// Gets the output directory for a mapper of the specified type.
    /// </summary>
    public string? GetDirectory(MapperType mapperType)
    {
        var modelDirectory = ModelDirectory;
        return mapperType == MapperType.Model && modelDirectory.HasValue()
            ? modelDirectory
            : Directory;
    }

    /// <summary>
    /// Gets or sets the namespace of the generated <c>IMapper&lt;TSource, TDestination&gt;</c> interface.
    /// </summary>
    /// <value>
    /// The namespace of the mapper interface.
    /// </value>
    public string? InterfaceNamespace
    {
        get => GetProperty();
        set => SetProperty(value);
    }

    /// <summary>
    /// Gets or sets the output directory of the generated <c>IMapper&lt;TSource, TDestination&gt;</c> interface.
    /// </summary>
    /// <value>
    /// The output directory of the mapper interface.
    /// </value>
    public string? InterfaceDirectory
    {
        get => GetProperty();
        set => SetProperty(value);
    }
}
