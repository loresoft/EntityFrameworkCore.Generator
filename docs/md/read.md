# Read Model Template

The read model template generates a read view model from an entity.  The read model is used to shape query results.  A read model is generated for each table and view.

This template is off by default.  Set `generate: true` or use the `--models` command line option to turn it on.

## Output

Example of a generated model class

```c#
public partial class StatusReadModel
    : EntityReadModel<Guid>
{
    #region Generated Properties
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
    #endregion
}
```

The model contains every entity property that isn't excluded.  This example excludes the `Id`, `Created`, `CreatedBy`, `Updated`, `UpdatedBy` and `RowVersion` properties with the [shared](shared.md) `exclude` configuration, and the base class supplies them instead.

## Configuration

The read model template has the following configuration that can be set in the yaml [configuration file](../configuration.md).  Values set here override the [shared model configuration](shared.md).

Example configuration

```YAML
model:
  read:
    generate: true
    name: '{Entity.Name}ReadModel'
    baseClass: 'EntityReadModel<{Entity.KeyType}>'
    attributes: '[Equatable]'
    namespace: '{Project.Namespace}.Domain.Models'
    directory: '{Project.Directory}\Domain\Models'
    exclude:
      entities:
        - 'Migrations'
      properties:
        - 'User\.PasswordHash$'
        - 'User\.ResetHash$'
```

### generate

Flag to enable generating the output for this template.  Default: `false`

### name

The model class name.  Default: `{Entity.Name}ReadModel`  *Variables Supported*

### baseClass

The base class to inherit from.  *Variables Supported*

### attributes

Attributes to add to the model class, for example `[Equatable]`.  *Variables Supported*

### namespace

The namespace for the model class.  Default: the shared `namespace`  *Variables Supported*

### directory

The directory location to write the source file.  Default: the shared `directory`  *Variables Supported*

### document

Include XML documentation for the generated model class.  Default: `false`

### header

Text written at the top of the file.  Default: the shared `header`  *Variables Supported*

### exclude

Lists of [match expressions](../configuration.md#match-expressions) for entities and properties to exclude from this model, combined with the shared `exclude` lists.

#### entities

Exclude all entities with a class name that matches any of the listed expressions.

#### properties

Exclude all properties that match any of the listed expressions.  The value to match is `Entity.Property`.

### include

Lists of match expressions for entities and properties to include even when they are excluded, combined with the shared `include` lists.  See [Shared Model Configuration](shared.md#include).

## Regeneration

The model template has one region that is replaced on [regeneration](../regeneration.md).

### Generated Properties

The `Generated Properties` region contains all the properties for the model that are mapped to an entity.  Attributes added to these properties are preserved on regeneration.
