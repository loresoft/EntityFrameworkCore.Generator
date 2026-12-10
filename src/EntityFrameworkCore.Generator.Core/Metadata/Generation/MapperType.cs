namespace EntityFrameworkCore.Generator.Metadata.Generation;

/// <summary>
/// The kind of classes an object mapper maps between.
/// </summary>
public enum MapperType
{
    /// <summary>
    /// Maps between an entity and one of its models.  Depends on the entity classes.
    /// </summary>
    Entity,

    /// <summary>
    /// Maps between two models of an entity.  Does not depend on the entity classes.
    /// </summary>
    Model
}
