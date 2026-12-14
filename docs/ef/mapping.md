# Entity Mapping Template

The entity mapping class template.  A mapping class is created for each table or view and maps the table to the entity and each column to a property using the Entity Framework fluent API.  The class is named `{Entity}Map` and implements `IEntityTypeConfiguration<TEntity>`.

## Output

Example of a generated entity mapping class

```C#
public class TaskMap
    : IEntityTypeConfiguration<Tracker.Core.Data.Entities.Task>
{
    public void Configure(EntityTypeBuilder<Tracker.Core.Data.Entities.Task> builder)
    {
        #region Generated Configure
        // table
        builder.ToTable(Table.Name, Table.Schema);

        builder
            .ToTable(tableBuilder => tableBuilder
                .IsTemporal(temporalBuilder =>
                {
                    temporalBuilder
                        .UseHistoryTable(Table.HistoryTable, Table.HistorySchema);
                    temporalBuilder
                        .HasPeriodStart(t => t.PeriodStart)
                        .HasColumnName(Columns.PeriodStart);
                    temporalBuilder
                        .HasPeriodEnd(t => t.PeriodEnd)
                        .HasColumnName(Columns.PeriodEnd);
                })
            );

        // key
        builder.HasKey(t => t.Id);

        // properties
        builder.Property(t => t.Id)
            .IsRequired()
            .HasColumnName(Columns.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("(newsequentialid())");

        builder.Property(t => t.StatusId)
            .IsRequired()
            .HasColumnName(Columns.StatusId)
            .HasColumnType("uniqueidentifier");

        builder.Property(t => t.Title)
            .IsRequired()
            .HasColumnName(Columns.Title)
            .HasColumnType("nvarchar(255)")
            .HasMaxLength(255);

        builder.Property(t => t.Description)
            .HasColumnName(Columns.Description)
            .HasColumnType("nvarchar(max)");

        builder.Property(t => t.AssignedId)
            .HasColumnName(Columns.AssignedId)
            .HasColumnType("uniqueidentifier");

        builder.Property(t => t.RowVersion)
            .IsRequired()
            .IsRowVersion()
            .IsConcurrencyToken()
            .HasColumnName(Columns.RowVersion)
            .HasColumnType("rowversion")
            .ValueGeneratedOnAddOrUpdate();

        builder.Property(t => t.PeriodStart)
            .IsRequired()
            .HasColumnName(Columns.PeriodStart)
            .HasColumnType("datetime2")
            .ValueGeneratedOnAddOrUpdate();

        builder.Property(t => t.PeriodEnd)
            .IsRequired()
            .HasColumnName(Columns.PeriodEnd)
            .HasColumnType("datetime2")
            .ValueGeneratedOnAddOrUpdate();

        // relationships
        builder.HasOne(t => t.Status)
            .WithMany(t => t.Tasks)
            .HasForeignKey(d => d.StatusId)
            .HasConstraintName("FK_Task_Status_StatusId");

        builder.HasOne(t => t.AssignedUser)
            .WithMany(t => t.AssignedTasks)
            .HasForeignKey(d => d.AssignedId)
            .HasConstraintName("FK_Task_User_AssignedId");

        #endregion
    }

    #region Generated Constants
    public readonly struct Table
    {
        public const string Schema = "dbo";
        public const string Name = "Task";
        public const string HistorySchema = "History";
        public const string HistoryTable = "TaskHistory";
    }

    public readonly struct Columns
    {
        public const string Id = "Id";
        public const string StatusId = "StatusId";
        public const string Title = "Title";
        public const string Description = "Description";
        public const string AssignedId = "AssignedId";
        public const string RowVersion = "RowVersion";
        public const string PeriodStart = "PeriodStart";
        public const string PeriodEnd = "PeriodEnd";
    }
    #endregion
}
```

The generated configuration references the `Table` and `Columns` constants instead of repeating the database names.  The constants can also be used in raw SQL or anywhere you need the database names, for example `TaskMap.Table.Name` or `TaskMap.Columns.Title`.  For temporal tables, `Table.HistoryTable` and `Table.HistorySchema` contain the history table name and schema; `HistorySchema` is only generated when the history table has a schema.

## Configuration

The mapping template has the following configuration that can be set in the yaml [configuration file](../configuration.md).

```YAML
data:
  mapping:
    namespace: '{Project.Namespace}.Data.Mapping'
    directory: '{Project.Directory}\Data\Mapping'
    temporal: true
    rowVersion: ByteArray
    document: false
```

### namespace

The namespace for the class.  Default: `{Project.Namespace}.Data.Mapping`  *Variables Supported*

### directory

The directory location to write the source file.  Default: `{Project.Directory}\Data\Mapping`  *Variables Supported*

### document

Include XML documentation for the generated class.  Default: `false`

### header

Text written at the top of the file, such as a comment or `#pragma` directive.  *Variables Supported*

### temporal

If temporal table mapping is enabled.  When `true`, SQL Server system-versioned temporal tables are mapped with `IsTemporal`, and the period columns are mapped to regular entity properties using `HasPeriodStart`/`HasPeriodEnd` (requires EF Core 11 or later).  When `false`, the period columns are generated as computed properties only.  Default: `true`

### rowVersion

How row version columns are mapped to entity properties.  Default: `ByteArray`

* **ByteArray** - map to `byte[]`
* **Long** - map to `long` with a value converter
* **ULong** - map to `ulong` with a value converter

## Regeneration

The mapping template has two regions that are replaced on [regeneration](../regeneration.md).

### Generated Configure

The `Generated Configure` region configures the table, key, property and relationship mappings for the entity.

### Generated Constants

The `Generated Constants` region contains the `Table` and `Columns` name constants, including the `HistoryTable` and `HistorySchema` constants for temporal tables.
