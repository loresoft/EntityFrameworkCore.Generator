using System.ComponentModel;

using EntityFrameworkCore.Generator.Options;

namespace EntityFrameworkCore.Generator.Serialization;

/// <summary>
/// Maps a native database type to a generated .NET system type.
/// </summary>
public class TypeMapping
{
    /// <summary>
    /// Gets or sets the native database type name.
    /// </summary>
    public string NativeType { get; set; } = null!;

    /// <summary>
    /// Gets or sets the generated .NET system type name.
    /// </summary>
    public string SystemType { get; set; } = null!;

    /// <summary>
    /// Gets or sets how the property is configured in the generated mapping class.
    /// </summary>
    [DefaultValue(PropertyMapping.Property)]
    public PropertyMapping PropertyMapping { get; set; } = PropertyMapping.Property;
}
