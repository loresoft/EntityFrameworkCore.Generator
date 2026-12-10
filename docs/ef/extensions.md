# Query Extensions Template

The query extensions template creates a static class of `IQueryable<T>` extension methods for each entity.  A method is created for the primary key, each index and each foreign key on the table.  The class is named `{Entity}Extensions`.

* The primary key creates `{uniquePrefix}Key` and `{uniquePrefix}KeyAsync` methods, for example `GetByKey`, that use `DbSet.Find` when possible
* A unique index creates `{uniquePrefix}{Columns}` and `{uniquePrefix}{Columns}Async` methods that return a single entity
* Other indexes and foreign keys create an `{indexPrefix}{Columns}` method that returns a filtered query

This template is off by default.  Set `generate: true` or use the `--extensions` command line option to turn it on.

## Output

Example of a generated query extension class

```C#
public static partial class TaskExtensions
{
    #region Generated Extensions
    public static IQueryable<Task> ByAssignedId(this IQueryable<Task> queryable, Guid? assignedId)
    {
        if (queryable is null)
            throw new ArgumentNullException(nameof(queryable));

        return queryable.Where(q => (q.AssignedId == assignedId || (assignedId == null && q.AssignedId == null)));
    }

    public static Task? GetByKey(this IQueryable<Task> queryable, Guid id)
    {
        if (queryable is null)
            throw new ArgumentNullException(nameof(queryable));

        if (queryable is DbSet<Task> dbSet)
            return dbSet.Find(id);

        return queryable.FirstOrDefault(q => q.Id == id);
    }

    public static async ValueTask<Task?> GetByKeyAsync(this IQueryable<Task> queryable, Guid id, CancellationToken cancellationToken = default)
    {
        if (queryable is null)
            throw new ArgumentNullException(nameof(queryable));

        if (queryable is DbSet<Task> dbSet)
            return await dbSet.FindAsync(new object[] { id }, cancellationToken);

        return await queryable.FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
    }

    public static IQueryable<Task> ByStatusId(this IQueryable<Task> queryable, Guid statusId)
    {
        if (queryable is null)
            throw new ArgumentNullException(nameof(queryable));

        return queryable.Where(q => q.StatusId == statusId);
    }

    #endregion
}
```

Example usage

```C#
var task = await dbContext.Tasks.GetByKeyAsync(id, cancellationToken);

var tasks = await dbContext.Tasks
    .ByStatusId(statusId)
    .ToListAsync(cancellationToken);
```

## Configuration

The query extension class has the following configuration that can be set in the yaml [configuration file](../configuration.md).

```YAML
data:
  query:
    generate: true
    indexPrefix: By
    uniquePrefix: GetBy
    namespace: '{Project.Namespace}.Data.Queries'
    directory: '{Project.Directory}\Data\Queries'
```

### generate

Flag to enable generating the output for this template.  Default: `false`

### namespace

The namespace for the class.  Default: `{Project.Namespace}.Data.Queries`  *Variables Supported*

### directory

The directory location to write the source file.  Default: `{Project.Directory}\Data\Queries`  *Variables Supported*

### indexPrefix

Prefix for query methods built from an index.  Default: `By`

### uniquePrefix

Prefix for query methods built from a unique index.  Default: `GetBy`

### document

Include XML documentation for the generated class.  Default: `false`

### header

Text written at the top of the file, such as a comment or `#pragma` directive.  *Variables Supported*

## Regeneration

The query extension template has one region that is replaced on [regeneration](../regeneration.md).

### Generated Extensions

The `Generated Extensions` region contains the generated query extension methods.
