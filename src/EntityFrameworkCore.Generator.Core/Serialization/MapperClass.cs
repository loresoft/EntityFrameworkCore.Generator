namespace EntityFrameworkCore.Generator.Serialization;

/// <summary>
/// View model mapper class options
/// </summary>
public class MapperClass : ClassBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MapperClass"/> class.
    /// </summary>
    public MapperClass()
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
    /// Gets or sets the namespace of the model to model mapper classes.  When not set, <see cref="ClassBase.Namespace"/> is used.
    /// </summary>
    public string? ModelNamespace { get; set; }

    /// <summary>
    /// Gets or sets the output directory of the model to model mapper classes.  When not set, <see cref="ClassBase.Directory"/> is used.
    /// </summary>
    public string? ModelDirectory { get; set; }

    /// <summary>
    /// Gets or sets the namespace of the generated <c>IMapper&lt;TSource, TDestination&gt;</c> interface.
    /// </summary>
    public string? InterfaceNamespace { get; set; }

    /// <summary>
    /// Gets or sets the output directory of the generated <c>IMapper&lt;TSource, TDestination&gt;</c> interface.
    /// </summary>
    public string? InterfaceDirectory { get; set; }
}
