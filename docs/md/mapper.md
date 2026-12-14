# Model Object Mapper Template

Creates a mapper class for each mapping between an entity and its generated models.  The mappers are plain C# that copies properties with assignments, so the generated project doesn't need a mapping library.  Each mapper is written to its own file and implements a generated `IMapper<TSource, TDestination>` interface.

This template is off by default.  Set `generate: true` or use the `--mapper` command line option to turn it on.  Mappers are generated from the view models, so at least one of the [Read](read.md), [Create](create.md) or [Update](update.md) model templates must be enabled too.

## Output

### Mapper interface

`IMapper.cs` is written once to `interfaceDirectory`.  Every generated mapper implements it.

```C#
public interface IMapper<in TSource, TDestination>
{
    [return: NotNullIfNotNull(nameof(source))]
    TDestination? Map(TSource? source);

    void Map(TSource source, TDestination destination);

    IQueryable<TDestination> ProjectTo(IQueryable<TSource> source);
}
```

### Mapper classes

Example of a generated mapper class

```C#
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Core.Domain.Models;

namespace Tracker.Core.Domain.Mapping;

internal sealed class StatusToStatusReadModelMapper
    : IMapper<Tracker.Core.Data.Entities.Status, StatusReadModel>
{
    private static readonly Expression<Func<Tracker.Core.Data.Entities.Status, StatusReadModel>> Projection = src => new StatusReadModel
    {
        #region Generated Projections
        Name = src.Name,
        Description = src.Description,
        DisplayOrder = src.DisplayOrder,
        IsActive = src.IsActive,
        #endregion

        // add custom projections below, outside the generated region, so they are kept on regeneration
        // keep them in sync with Map, and use only expressions the database provider can translate
        // e.g. denormalize a related entity, translated to a join so no Include is needed
        // PriorityName = src.Priority.Name,
    };

    [return: NotNullIfNotNull(nameof(source))]
    public StatusReadModel? Map(Tracker.Core.Data.Entities.Status? source)
    {
        if (source is null)
            return default;

        var destination = new StatusReadModel();
        Map(source, destination);

        return destination;
    }

    public void Map(Tracker.Core.Data.Entities.Status source, StatusReadModel destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.Name = source.Name;
        destination.Description = source.Description;
        destination.DisplayOrder = source.DisplayOrder;
        destination.IsActive = source.IsActive;
        #endregion

        // add custom mappings below, outside the generated region, so they are kept on regeneration
        // e.g. denormalize a related entity, the navigation property must be loaded with Include
        // destination.PriorityName = source.Priority?.Name;
    }

    public IQueryable<StatusReadModel> ProjectTo(IQueryable<Tracker.Core.Data.Entities.Status> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
```

A property is mapped when the source and destination classes both have a generated property with that name.  Model properties are copied from the entity, so matched properties always have the same type.  Collection and complex type properties are copied by reference.

Mappers from an entity show how to denormalize a related entity in the comments after the regions.  Mappers from a model, which have no navigation properties, show `Id` instead.

`ProjectTo` passes the `Projection` expression to `Select`, so Entity Framework Core translates it to SQL and only the mapped columns are queried.  The expression is a static field, so it is built once and reused.  An inline lambda would rebuild the expression tree on every call.

All `using` directives are written before the namespace declaration.  The model namespaces, and the `IMapper` interface namespace when it's different from the mapper namespace, are imported.  Entity types are written with their full name, as in the `DbContext`, so an entity named `Task` or `Object` doesn't conflict with `System` types or global usings.

The following mappers are created when the models exist

| Source       | Destination  | Default class name                           |
| ------------ | ------------ | -------------------------------------------- |
| Entity       | Read model   | `StatusToStatusReadModelMapper`              |
| Create model | Entity       | `StatusCreateModelToStatusMapper`            |
| Entity       | Update model | `StatusToStatusUpdateModelMapper`            |
| Update model | Entity       | `StatusUpdateModelToStatusMapper`            |
| Read model   | Update model | `StatusReadModelToStatusUpdateModelMapper`   |
| Read model   | Create model | `StatusReadModelToStatusCreateModelMapper`   |
| Update model | Create model | `StatusUpdateModelToStatusCreateModelMapper` |

The first four are entity mappers, which reference the entity classes.  The last three are model mappers, which only reference the models.  The two kinds can be written to different projects, see [Shared Model Projects](#shared-model-projects).

## Custom Mapping

Add custom mappings outside the generated regions.  Regeneration only replaces the `Generated Mappings` and `Generated Projections` regions, so your code is kept.

Properties the generator doesn't know about need a custom mapping.  These include properties inherited from a model `baseClass`, properties added to a model outside its generated region, and values computed from navigation properties.  Add each one to both `Map` and the `Projection` expression.

```C#
public void Map(Task source, TaskReadModel destination)
{
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(destination);

    #region Generated Mappings
    destination.StatusId = source.StatusId;
    destination.Title = source.Title;
    #endregion

    destination.Id = source.Id;
    destination.RowVersion = Convert.ToBase64String(source.RowVersion);
    destination.StatusName = source.Status?.Name;
}

private static readonly Expression<Func<Task, TaskReadModel>> Projection = src => new TaskReadModel
{
    #region Generated Projections
    StatusId = src.StatusId,
    Title = src.Title,
    #endregion

    Id = src.Id,
    RowVersion = Convert.ToBase64String(src.RowVersion),
    StatusName = src.Status.Name,
};
```

The projection is translated by Entity Framework Core, so custom projections can only use expressions your database provider can translate.  Because `Projection` is static, it can't use instance members of the mapper, such as injected services.

To skip a generated property, exclude it from the model with the model `exclude` option.  Don't remove the line from the region, because it comes back on the next run.

## Registration

Register the mappers with dependency injection, either manually or with the `attributes` option and a registration library such as [Injectio](https://github.com/loresoft/Injectio).

```YAML
model:
  mapper:
    generate: true
    attributes: '[RegisterSingleton<IMapper<{Mapper.Source}, {Mapper.Destination}>>]'
```

The mappers don't have state, so a singleton lifetime is safe.  Inject the specific mapper you need.

Mapper classes are `internal sealed`, and the `IMapper<TSource, TDestination>` interface is public.  Code in other projects uses the mappers through the interface, so register them from the project that contains them, for example with Injectio attributes.  Assembly scanning libraries often skip internal classes by default; with Scrutor, use `AddClasses(publicOnly: false)`.

```C#
public class StatusService(TrackerContext dataContext, IMapper<Status, StatusReadModel> readMapper)
{
    public Task<List<StatusReadModel>> GetAll(CancellationToken cancellationToken)
    {
        var query = dataContext.Statuses.AsNoTracking();

        return readMapper
            .ProjectTo(query)
            .ToListAsync(cancellationToken);
    }
}
```

## Shared Model Projects

A Blazor WebAssembly client can't use Entity Framework Core or the entity classes, but it can share the models, validators and model mappers with the server.  Use `modelNamespace` and `modelDirectory` to write the model to model mappers to a shared project, and keep the entity mappers with the entities in the server project.

| Output         | Project | Options                                    |
| -------------- | ------- | ------------------------------------------ |
| Entity mappers | Server  | `namespace`, `directory`                   |
| Model mappers  | Shared  | `modelNamespace`, `modelDirectory`         |
| `IMapper.cs`   | Shared  | `interfaceNamespace`, `interfaceDirectory` |

Put the interface in the shared project too, because both kinds of mapper implement it.  The server project references the shared project.

```YAML
project:
  namespace: 'Tracker.Core'
  directory: .\Tracker.Core
model:
  shared:
    namespace: 'Tracker.Shared.Models'
    directory: '{Project.Directory}\..\Tracker.Shared\{Entity.Name}\Models'
  mapper:
    generate: true
    # entity <-> model mappers, server only
    namespace: '{Project.Namespace}.Domain.Mapping'
    directory: '{Project.Directory}\Domain\{Entity.Name}\Mapping'
    # model <-> model mappers, shared with the client
    modelNamespace: 'Tracker.Shared.Mapping'
    modelDirectory: '{Project.Directory}\..\Tracker.Shared\{Entity.Name}\Mapping'
    interfaceNamespace: 'Tracker.Shared.Mapping'
    interfaceDirectory: '{Project.Directory}\..\Tracker.Shared\Mapping'
  validator:
    generate: true
    namespace: 'Tracker.Shared.Validation'
    directory: '{Project.Directory}\..\Tracker.Shared\{Entity.Name}\Validation'
```

The `sample/Tracker/Tracker.Split.Core` and `sample/Tracker/Tracker.Split.Shared` projects are a complete example.  Run the `generate` command in `Tracker.Split.Core`; it also writes the shared project.

`ProjectTo` uses `IQueryable` from `System.Linq`, which is available in Blazor WebAssembly, so the shared mappers don't need any package.  Call `AsQueryable()` to project an in-memory collection.

## Configuration

Example configuration

```YAML
model:
  mapper:
    generate: true
    name: '{Mapper.Source}To{Mapper.Destination}Mapper'
    namespace: '{Project.Namespace}.Domain.Mapping'
    directory: '{Project.Directory}\Domain\{Entity.Name}\Mapping'
    interfaceNamespace: '{Project.Namespace}.Domain'
    interfaceDirectory: '{Project.Directory}\Domain'
```

### generate

Flag to enable generating the output for this template.  Default: `false`

### name

The mapper class name.  Default: `{Mapper.Source}To{Mapper.Destination}Mapper`  *Variables Supported*

The `{Mapper.Source}` and `{Mapper.Destination}` variables are the source and destination class names of the current mapper.  The name must be unique for each mapper, so include both variables.

### attributes

Attributes to add to the mapper class, for example a dependency injection registration attribute.  *Variables Supported*

### namespace

The namespace for the mapper class.  Default: `{Project.Namespace}.Domain.Mapping`  *Variables Supported*

### directory

The directory location to write the source files.  Default: `{Project.Directory}\Domain\Mapping`  *Variables Supported*

### modelNamespace

The namespace for the model to model mapper classes, such as read model to update model.  These mappers don't reference the entity classes.  When not set, `namespace` is used.  *Variables Supported*

### modelDirectory

The directory location to write the model to model mapper source files.  When not set, `directory` is used.  *Variables Supported*

### interfaceNamespace

The namespace for the `IMapper<TSource, TDestination>` interface.  Default: `{Project.Namespace}.Domain`  *Variables Supported*

### interfaceDirectory

The directory location to write `IMapper.cs`.  Default: `{Project.Directory}\Domain`  *Variables Supported*

The interface is shared by all mappers, so don't use entity variables such as `{Entity.Name}` in this option.

### document

Include XML documentation for the generated mapper class.  Default: `false`

### header

Text written at the top of the file.  *Variables Supported*

!!! note
    The `baseClass` option is not used by this template.  Mappers always implement `IMapper<TSource, TDestination>`.

## Regeneration

The mapper template supports regeneration.  When a mapper file already exists, the `Generated Mappings` region in `Map` and the `Generated Projections` region in the `Projection` expression are replaced, so columns added to or removed from the database are picked up on the next run.  Everything outside those regions is kept.

`IMapper.cs` has no generated regions.  It is only created if it doesn't already exist.

## Migrating from AutoMapper

Earlier versions generated one AutoMapper `Profile` per entity.  To migrate an existing project

1. Update the `mapper` section of `generation.yml`.  Remove `baseClass`, and change `name` to include `{Mapper.Source}` and `{Mapper.Destination}`, or remove it to use the default.
2. Run the `generate` command to create `IMapper.cs` and the mapper classes.
3. Move any custom `ForMember` configuration from the old `{Entity.Name}Profile` classes into the new mappers, outside the generated regions, then delete the old profile files.
4. Replace `AutoMapper.IMapper` with the specific `IMapper<TSource, TDestination>` you need.  Replace `mapper.Map<TDestination>(source)` with `mapper.Map(source)`, and `query.ProjectTo<T>(configurationProvider)` with `mapper.ProjectTo(query)`.
5. Remove the `AutoMapper` package reference.
6. Generated classes are no longer `partial`.  The class declaration is outside the generated regions, so existing files keep `partial` until they are deleted and regenerated.
