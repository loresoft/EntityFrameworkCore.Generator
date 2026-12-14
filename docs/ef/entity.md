# Entity Template

The entity class template.  An entity class is created for each table and view in the database, with a property for each column and a navigation property for each relationship.

## Output

Example of a generated entity class

```C#
public class Status
{
    public Status()
    {
        #region Generated Constructor
        Tasks = new List<Task>();
        #endregion
    }

    #region Generated Properties
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset Updated { get; set; }

    public string? UpdatedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;
    #endregion

    #region Generated Relationships
    public virtual ICollection<Task> Tasks { get; set; }
    #endregion
}
```

Nullable annotations such as `string?` and `= null!` are generated when `project.nullable` is `true`.

## Configuration

The entity template has the following configuration that can be set in the yaml [configuration file](../configuration.md).

Example configuration

```YAML
data:
  entity:
    namespace: '{Project.Namespace}.Data.Entities'
    directory: '{Project.Directory}\Data\Entities'
    entityNaming: Singular
    relationshipNaming: Plural
    prefixWithSchemaName: false
    typeMapping:
      - nativeType: geometry
        systemType: NetTopologySuite.Geometries.Geometry
      - nativeType: dbo.StringList
        systemType: List<string?>
        propertyMapping: PrimitiveCollection
    systemTypeAnnotation: Generator:SystemType
    propertyMappingAnnotation: Generator:PropertyMapping
    renaming:
      entities:
        - ^(sp|tbl|udf|vw)_
      properties:
        - ^{Table.Name}(?=Id|Name)    
```

### name

The class name of the entity.  When not set, the name is generated from the table name using `entityNaming` and `renaming`.  _Variables Supported_

```YAML
data:
  entity:
    name: '{Table.Schema}{Table.Name}'
```

### namespace

The namespace for the class.  Default: `{Project.Namespace}.Data.Entities`  _Variables Supported_

### directory

The directory location to write the source file.  Default: `{Project.Directory}\Data\Entities`  _Variables Supported_

### baseClass

The base class or interfaces for the entity class.  _Variables Supported_, including entity variables such as `{Entity.Name}` and `{Entity.KeyType}`.

```YAML
data:
  entity:
    baseClass: 'IHaveIdentifier<{Entity.KeyType}>, ITrackCreated, ITrackUpdated'
```

The base class is only written when the entity file is first created.  Existing entity files keep their class declaration on regeneration.

### entityNaming

Control how to generate entity class names from the table name. Default: `Singular`

- **Preserve** - Keep table name as entity name
- **Plural** - Use the plural form of the table name
- **Singular** - Use the singular form of the table name

### relationshipNaming

Configuration on how to generate relationship property names. Default: `Plural`

- **Preserve** - Keep underlying entity name as property name
- **Plural** - Use the plural form of the entity name
- **Suffix** - Add 'List' to the end of the entity name

### prefixWithSchemaName

**Obsolete** Use the name option for more flexibility.

Control if class names should be generated with schema name prefixed eg. dbo.MyTable = DboMyTable. Default: `false`

### document

Include XML documentation for the generated class. Default: `false`

### mappingAttributes

Include data annotation mapping attributes, such as `[Table]`, `[Key]` and `[Column]`, on the entity classes.  Default: `false`

### header

Text written at the top of the file, such as a comment or `#pragma` directive.  _Variables Supported_

### typeMapping

Map a native database type to the generated .NET system type used for entity and model properties.
Native type matching is case-insensitive.

Column annotations can override the generated .NET system type before `typeMapping` is applied. Set `systemTypeAnnotation` to the annotation name to read. The default annotation name is `Generator:SystemType`.

Type resolution precedence is:

1. Column annotation matching `systemTypeAnnotation`.
2. `typeMapping` native type match.
3. The provider-inferred .NET type.

```YAML
data:
  entity:
    systemTypeAnnotation: Generator:SystemType
    typeMapping:
      - nativeType: geometry
        systemType: NetTopologySuite.Geometries.Geometry
      - nativeType: dbo.StringList
        systemType: List<string?>
```

For SQL Server, column-level extended properties can provide the default annotation:

```SQL
EXEC sys.sp_addextendedproperty
    @name = N'Generator:SystemType',
    @value = N'string[]',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'StringListUsage',
    @level2type = N'COLUMN',
    @level2name = N'Values';
```

Provider support for database-backed column annotations depends on the schema reader. If a provider does not expose custom column annotations, `typeMapping` remains the portable fallback.

#### propertyMapping

Controls how a type-mapped property is configured in the generated mapping class. Default: `Property`.

| Value                 | Generated mapping                                                         | Use for                                                                                             |
| --------------------- | ------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------- |
| `Property`            | `builder.Property(t => t.Name)`                                           | Scalar values, including types handled by a provider plugin such as `Geometry`.                     |
| `PrimitiveCollection` | `builder.PrimitiveCollection(t => t.Tags)`                                | Collections of primitive values such as `List<string>` or `int[]` stored in a JSON or array column. |
| `ComplexProperty`     | `builder.ComplexProperty(t => t.Address, b => b.ToJson(Columns.Address))` | A single complex type stored in a JSON column.                                                      |
| `ComplexCollection`   | `builder.ComplexCollection(t => t.Lines, b => b.ToJson(Columns.Lines))`   | A collection of complex types stored in a JSON column.                                              |

```YAML
data:
  entity:
    typeMapping:
      - nativeType: json
        systemType: List<string>
        propertyMapping: PrimitiveCollection
```

Generated mapping for a `json` column named `Tags`:

```csharp
builder.PrimitiveCollection(t => t.Tags)
    .IsRequired()
    .HasColumnName(Columns.Tags)
    .HasColumnType("json");
```

`ComplexProperty` and `ComplexCollection` require Entity Framework Core 10 or later. The complex types named by `systemType` are not generated; define them in your project, for example in a separate file or a shared namespace. Mapping attributes (`[Column]`) are not generated for complex JSON properties.

Because a native type such as `json` is often shared by columns with different shapes, the property mapping can also be set per column with a column annotation. Set `propertyMappingAnnotation` to the annotation name to read. The default annotation name is `Generator:PropertyMapping`, and the value must be one of the values above (case-insensitive). Invalid values are logged and ignored.

Property mapping resolution precedence is:

1. Column annotation matching `propertyMappingAnnotation`.
2. `propertyMapping` of the matching `typeMapping` native type.
3. `Property`.

For SQL Server, combine both annotations to map a `json` column to a complex type:

```SQL
EXEC sys.sp_addextendedproperty
    @name = N'Generator:SystemType', @value = N'ShippingAddress',
    @level0type = N'SCHEMA', @level0name = N'dbo',
    @level1type = N'TABLE', @level1name = N'Order',
    @level2type = N'COLUMN', @level2name = N'ShippingAddress';

EXEC sys.sp_addextendedproperty
    @name = N'Generator:PropertyMapping', @value = N'ComplexProperty',
    @level0type = N'SCHEMA', @level0name = N'dbo',
    @level1type = N'TABLE', @level1name = N'Order',
    @level2type = N'COLUMN', @level2name = N'ShippingAddress';
```

### systemTypeAnnotation

The column annotation name used to override the generated .NET system type. Default: `Generator:SystemType`.

Set this value when your database schema reader exposes a different column annotation key.

### propertyMappingAnnotation

The column annotation name used to override the [property mapping](#propertymapping) for a column. Default: `Generator:PropertyMapping`.

### renaming

Rename entities and properties with regular expressions.  The text matched by each expression is removed from the name.  Only `regex` or plain string expressions are used for renaming.  If an expression would remove the whole name, the original name is kept.

```YAML
data:
  entity:
    renaming:
      entities:
        - ^(sp|tbl|udf|vw)_         # tbl_Customer => Customer
      properties:
        - ^{Table.Name}(?=Id|Name)  # CustomerId on Customer table => Id
```

#### entities

List of regular expressions to clean entity names.

#### properties

List of regular expressions to clean property names.  _Variables Supported_

## Regeneration

The entity template has three regions that are replaced on [regeneration](../regeneration.md).

### Generated Constructor

The `Generated Constructor` region initializes any relationship collection in the constructor.

### Generated Properties

The `Generated Properties` region contains all the properties that are mapped to columns for the entity.

Property rename is supported. The rename will be discovered during the parsing phase of the source generation.

!!! warning
    Attributes added to entity properties are not preserved.  The `Generated Properties` and `Generated Relationships` regions are fully replaced on regeneration, so any attribute you add to a generated property, such as `[JsonIgnore]` or `[Precision]`, is removed.  Unlike [model properties](../md/read.md#regeneration), entity property attributes are not parsed and written back.

    Use the fluent API instead.  Add the configuration to the mapping class `Configure` method after the `Generated Configure` region, which is preserved on regeneration.

    ```C#
    public void Configure(EntityTypeBuilder<Task> builder)
    {
        #region Generated Configure
        // ...
        #endregion

        builder.Property(t => t.Title).UseCollation("SQL_Latin1_General_CP1_CI_AS");
        builder.Ignore(t => t.DisplayName);
    }
    ```

### Generated Relationships

The `Generated Relationships` region contains all the relationship navigation properties.

Property rename is supported. The rename will be discovered during the parsing phase of the source generation.
