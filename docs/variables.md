# Configuration Variables

Entity Framework Core Generator supports context variables in the yaml configuration file.

## Variable syntax

To use the variable in the yaml file, wrap them with `{}` brackets.  Example `{Database.Name}`

The `baseClass`, `attributes`, `header` and `directory` options are evaluated when the file is written, so the entity variables (`{Table.*}`, `{Entity.*}`) are available.  For model and validator classes `{Model.Name}` is also available, and for mapper classes `{Mapper.Source}` and `{Mapper.Destination}` are available.

A variable that isn't defined evaluates to an empty string.  To write a literal bracket, double it.  For example `{{` outputs `{` and `}}` outputs `}`.

Text configuration values can also be referenced as variables using their path in the file.  For example `{Project.Namespace}`, `{Project.Directory}` or `{Data.Entity.Namespace}`.


## Common Variables

The following are common variables to use in the configuration file

### Database Name

`{Database.Name}` is the name of the database used for generation, converted to a valid C# identifier

### Project Namespace

`{Project.Namespace}` The root namespace for the generated project files

### Project Directory

`{Project.Directory}` The root directory for the files generated

### Table Schema

`{Table.Schema}` is the name of the current table schema

### Table Name

`{Table.Name}` is the name of the current table

### Entity Name

`{Entity.Name}` is the name of the current entity

### Entity Plural Name

`{Entity.Plural}` is the plural name of the current entity

### Entity Key Type

`{Entity.KeyType}` is the C# type of the current entity primary key.  For a single column key, this is the key property type, for example `int` or `System.Guid`.  For a composite key, this is a tuple of the key property types, for example `(int, string)`.  If the entity has no primary key, such as a view, the variable is empty.

```YAML
model:
  read:
    generate: true
    name: '{Entity.Name}ReadModel'
    baseClass: 'EntityReadModel<{Entity.KeyType}>'
```

### Model Name

`{Model.Name}` is the name of the current model

### Mapper Source and Destination

`{Mapper.Source}` and `{Mapper.Destination}` are the source and destination class names of the current [object mapper](md/mapper.md), for example `Status` and `StatusReadModel`

```YAML
model:
  mapper:
    generate: true
    name: '{Mapper.Source}To{Mapper.Destination}Mapper'
```
## Examples

Use the table schema to organize entities into folders

```YAML
data:
  context:
    name: '{Database.Name}Context'
    baseClass: DbContext
    propertyNaming: Plural
    namespace: '{Project.Namespace}.Data'
    directory: '{Project.Directory}\Data'
  entity:
    name: '{Table.Schema}{Table.Name}'
    namespace: '{Project.Namespace}.Data.{Table.Schema}.Entities'
    directory: '{Project.Directory}\Data\{Table.Schema}\Entities'
  mapping:
    namespace: '{Project.Namespace}.Data.{Table.Schema}.Mapping'
    directory: '{Project.Directory}\Data\{Table.Schema}\Mapping'
  query:
    generate: true
    indexPrefix: By
    uniquePrefix: GetBy
    namespace: '{Project.Namespace}.Data.{Table.Schema}.Queries'
    directory: '{Project.Directory}\Data\{Table.Schema}\Queries'
```

Use the entity name to sort domain models into folders

```YAML
model:
  shared:
    namespace: '{Project.Namespace}.Domain.Models'
    directory: '{Project.Directory}\Domain\{Entity.Name}\Models'
  read:
    generate: true
    name: '{Entity.Name}ReadModel'
    baseClass: 'EntityReadModel'
  create:
    generate: true
    name: '{Entity.Name}CreateModel'
    baseClass: 'EntityCreateModel'
  update:
    generate: true
    name: '{Entity.Name}UpdateModel'
    baseClass: EntityUpdateModel
  mapper:
    generate: true
    name: '{Mapper.Source}To{Mapper.Destination}Mapper'
    namespace: '{Project.Namespace}.Domain.Mapping'
    directory: '{Project.Directory}\Domain\{Entity.Name}\Mapping'
  validator:
    generate: true
    name: '{Model.Name}Validator'
    baseClass: 'AbstractValidator<{Model.Name}>'
    namespace: '{Project.Namespace}.Domain.Validation'
    directory: '{Project.Directory}\Domain\{Entity.Name}\Validation'
```
