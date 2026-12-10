# Model Object Mapper Template

Creates an [AutoMapper](https://automapper.org/) profile for each entity that maps between the entity and its generated models.  Requires the `AutoMapper` NuGet package in the generated project.

This template is off by default.  Set `generate: true` or use the `--mapper` command line option to turn it on.  Profiles are generated from the view models, so at least one of the [Read](read.md), [Create](create.md) or [Update](update.md) model templates must be enabled too.

## Output

Example of a mapper profile class

```C#
public partial class StatusProfile
    : Profile
{
    public StatusProfile()
    {
        CreateMap<Status, StatusReadModel>();

        CreateMap<StatusCreateModel, Status>();

        CreateMap<Status, StatusCreateModel>();

        CreateMap<Status, StatusUpdateModel>();

        CreateMap<StatusUpdateModel, Status>();

        CreateMap<StatusReadModel, StatusUpdateModel>();
    }
}
```

The following maps are created when the models exist

* Entity to read model
* Create model to entity, and entity to create model
* Entity to update model, and update model to entity
* Read model to update model

## Configuration

The mapper template has the following configuration that can be set in the yaml [configuration file](../configuration.md).

Example configuration

```YAML
model:
  mapper:
    generate: true
    name: '{Entity.Name}Profile'
    baseClass: Profile
    namespace: '{Project.Namespace}.Domain.Mapping'
    directory: '{Project.Directory}\Domain\Mapping'
```

### generate

Flag to enable generating the output for this template.  Default: `false`

### name

The mapper class name.  Default: `{Entity.Name}Profile`  *Variables Supported*

### baseClass

The base class to inherit from.  Default: `AutoMapper.Profile`  *Variables Supported*

### attributes

Attributes to add to the mapper class.  *Variables Supported*

### namespace

The namespace for the mapper class.  Default: `{Project.Namespace}.Domain.Mapping`  *Variables Supported*

### directory

The directory location to write the source file.  Default: `{Project.Directory}\Domain\Mapping`  *Variables Supported*

### document

Include XML documentation for the generated mapper class.  Default: `false`

### header

Text written at the top of the file.  *Variables Supported*

## Regeneration

The mapper template does not support regeneration.  The mapper class is only created if one doesn't already exist for an entity.  Delete the file to have it recreated, for example after enabling another model template.
