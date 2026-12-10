# Shared Model Configuration

The [Read](read.md), [Create](create.md) and [Update](update.md) model templates share the following [configuration](../configuration.md).  Shared values apply to all the model templates and can be overridden or extended in each template's own section.

## Configuration

Example configuration

```YAML
model:
  shared:
    namespace: '{Project.Namespace}.Domain.Models'
    directory: '{Project.Directory}\Domain\{Entity.Name}\Models'
    header: '#pragma warning disable IDE0130 // Namespace does not match folder structure'
    exclude:
      entities:
        - 'EmailDelivery'
        - 'UserLogin'
      properties:
        - '\.Id$'
        - '\.Created$'
        - '\.RowVersion$'
        - 'User\.PasswordHash$'
    include:
      properties:
        - 'Task\.Id$'
```

### namespace

The namespace for the model classes.  Used when a model template doesn't set its own `namespace`.  Default: `{Project.Namespace}.Domain.Models`  *Variables Supported*

### directory

The directory location to write the model source files.  Used when a model template doesn't set its own `directory`.  Default: `{Project.Directory}\Domain\Models`  *Variables Supported*

### header

Text written at the top of each model file.  Used when a model template doesn't set its own `header`.  *Variables Supported*

### exclude

Lists of [match expressions](../configuration.md#match-expressions) for entities and properties to exclude from all models.  By default, every entity and every property is included in the models.

#### entities

Exclude all entities with a class name that matches any of the listed expressions.  No models are generated for an excluded entity.

#### properties

Exclude all properties that match any of the listed expressions.  The value to match is the entity class name and the property name, `Entity.Property`.

### include

Lists of match expressions for entities and properties to include even when they match an `exclude` expression.  Include takes precedence over exclude.  Include does not limit the models to only the listed items.

#### entities

Include entities with a class name that matches any of the listed expressions.

#### properties

Include properties that match any of the listed expressions.  The value to match is `Entity.Property`.

## Combining Shared and Model Settings

The `include` and `exclude` lists of each model template are combined with the shared lists.  For example, to exclude the primary key from the create and update models but keep it on the read model

```YAML
model:
  create:
    exclude:
      properties:
        - '\.Id$'
  update:
    exclude:
      properties:
        - '\.Id$'
```
