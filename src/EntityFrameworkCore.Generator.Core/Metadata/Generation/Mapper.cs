using System.Diagnostics;

namespace EntityFrameworkCore.Generator.Metadata.Generation;

/// <summary>
/// An object mapper that maps a source class to a destination class.
/// </summary>
[DebuggerDisplay("Class: {MapperClass}, Source: {SourceClass}, Destination: {DestinationClass}")]
public class Mapper : ModelBase, IOptionVariable
{
    /// <summary>
    /// Gets or sets the entity this mapper belongs to.
    /// </summary>
    public Entity Entity { get; set; } = null!;

    /// <summary>
    /// Gets or sets the kind of classes this mapper maps between.
    /// </summary>
    public MapperType MapperType { get; set; }

    /// <summary>
    /// Gets or sets the namespace of the source class.
    /// </summary>
    public string SourceNamespace { get; set; } = null!;

    /// <summary>
    /// Gets or sets the name of the source class.
    /// </summary>
    public string SourceClass { get; set; } = null!;

    /// <summary>
    /// Gets or sets the namespace of the destination class.
    /// </summary>
    public string DestinationNamespace { get; set; } = null!;

    /// <summary>
    /// Gets or sets the name of the destination class.
    /// </summary>
    public string DestinationClass { get; set; } = null!;

    /// <summary>
    /// Gets or sets the properties of the source class.
    /// </summary>
    public PropertyCollection SourceProperties { get; set; } = [];

    /// <summary>
    /// Gets or sets the properties of the destination class.
    /// </summary>
    public PropertyCollection DestinationProperties { get; set; } = [];

    /// <summary>
    /// Gets the properties to map, the destination properties that have a source property with the same name.
    /// </summary>
    /// <returns>The source and destination property pairs, in destination property order.</returns>
    public IEnumerable<(Property Source, Property Destination)> GetPropertyMaps()
    {
        foreach (var destination in DestinationProperties)
        {
            var source = SourceProperties.Find(p => string.Equals(p.PropertyName, destination.PropertyName, StringComparison.Ordinal));
            if (source != null)
                yield return (source, destination);
        }
    }

    /// <summary>
    /// Gets or sets the mapper namespace.
    /// </summary>
    public string MapperNamespace { get; set; } = null!;

    /// <summary>
    /// Gets or sets the name of the mapper class.
    /// </summary>
    public string MapperClass { get; set; } = null!;

    void IOptionVariable.Set(VariableDictionary variableDictionary)
    {
        variableDictionary.Set(VariableConstants.MapperSource, SourceClass);
        variableDictionary.Set(VariableConstants.MapperDestination, DestinationClass);
    }

    void IOptionVariable.Remove(VariableDictionary variableDictionary)
    {
        variableDictionary.Remove(VariableConstants.MapperSource);
        variableDictionary.Remove(VariableConstants.MapperDestination);
    }
}
