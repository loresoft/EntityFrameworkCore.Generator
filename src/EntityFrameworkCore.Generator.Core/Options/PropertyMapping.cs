namespace EntityFrameworkCore.Generator.Options;

/// <summary>
/// How an entity property is configured in the generated Entity Framework mapping class
/// </summary>
public enum PropertyMapping
{
    /// <summary>
    /// Map as a scalar property using <c>builder.Property(...)</c>, default
    /// </summary>
    Property = 0,
    /// <summary>
    /// Map as a primitive collection using <c>builder.PrimitiveCollection(...)</c>.
    /// Use for collections of primitive values such as <c>List&lt;string&gt;</c> or <c>int[]</c> stored in a JSON or array column.
    /// </summary>
    PrimitiveCollection = 1,
    /// <summary>
    /// Map as a complex type stored in a JSON column using <c>builder.ComplexProperty(..., b => b.ToJson(...))</c>
    /// </summary>
    ComplexProperty = 2,
    /// <summary>
    /// Map as a collection of complex types stored in a JSON column using <c>builder.ComplexCollection(..., b => b.ToJson(...))</c>
    /// </summary>
    ComplexCollection = 3,
}
