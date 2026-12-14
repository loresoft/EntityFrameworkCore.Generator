using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tracker.Split.Core.Data.Mapping;

/// <summary>
/// Configures Entity Framework Core mapping for the <see cref="Tracker.Split.Core.Data.Entities.Task" /> entity mapped to the <c>dbo.Task</c> table.
/// </summary>
public class TaskMap
    : IEntityTypeConfiguration<Tracker.Split.Core.Data.Entities.Task>
{
    /// <summary>
    /// Configures the table, key, property, and relationship mappings for <see cref="Tracker.Split.Core.Data.Entities.Task" />.
    /// </summary>
    /// <param name="builder">The builder used to configure <see cref="Tracker.Split.Core.Data.Entities.Task" />.</param>
    public void Configure(EntityTypeBuilder<Tracker.Split.Core.Data.Entities.Task> builder)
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

        builder.Property(t => t.PriorityId)
            .HasColumnName(Columns.PriorityId)
            .HasColumnType("uniqueidentifier");

        builder.Property(t => t.Title)
            .IsRequired()
            .HasColumnName(Columns.Title)
            .HasColumnType("nvarchar(255)")
            .HasMaxLength(255);

        builder.Property(t => t.Description)
            .HasColumnName(Columns.Description)
            .HasColumnType("nvarchar(max)");

        builder.Property(t => t.StartDate)
            .HasColumnName(Columns.StartDate)
            .HasColumnType("datetimeoffset");

        builder.Property(t => t.DueDate)
            .HasColumnName(Columns.DueDate)
            .HasColumnType("datetimeoffset");

        builder.Property(t => t.CompleteDate)
            .HasColumnName(Columns.CompleteDate)
            .HasColumnType("datetimeoffset");

        builder.Property(t => t.AssignedId)
            .HasColumnName(Columns.AssignedId)
            .HasColumnType("uniqueidentifier");

        builder.Property(t => t.TenantId)
            .IsRequired()
            .HasColumnName(Columns.TenantId)
            .HasColumnType("uniqueidentifier");

        builder.Property(t => t.Created)
            .IsRequired()
            .HasColumnName(Columns.Created)
            .HasColumnType("datetimeoffset")
            .HasDefaultValueSql("(sysutcdatetime())");

        builder.Property(t => t.CreatedBy)
            .HasColumnName(Columns.CreatedBy)
            .HasColumnType("nvarchar(100)")
            .HasMaxLength(100);

        builder.Property(t => t.Updated)
            .IsRequired()
            .HasColumnName(Columns.Updated)
            .HasColumnType("datetimeoffset")
            .HasDefaultValueSql("(sysutcdatetime())");

        builder.Property(t => t.UpdatedBy)
            .HasColumnName(Columns.UpdatedBy)
            .HasColumnType("nvarchar(100)")
            .HasMaxLength(100);

        builder.Property(t => t.RowVersion)
            .IsRequired()
            .HasConversion<byte[]>()
            .IsRowVersion()
            .IsConcurrencyToken()
            .HasColumnName(Columns.RowVersion)
            .HasColumnType("rowversion")
            .ValueGeneratedOnAddOrUpdate();

        builder.Property(t => t.PeriodStart)
            .IsRequired()
            .HasColumnName(Columns.PeriodStart)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("(sysutcdatetime())")
            .ValueGeneratedOnAddOrUpdate();

        builder.Property(t => t.PeriodEnd)
            .IsRequired()
            .HasColumnName(Columns.PeriodEnd)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("('9999-12-31 23:59:59.9999999')")
            .ValueGeneratedOnAddOrUpdate();

        // relationships
        builder.HasOne(t => t.Priority)
            .WithMany(t => t.Tasks)
            .HasForeignKey(d => d.PriorityId)
            .HasConstraintName("FK_Task_Priority_PriorityId");

        builder.HasOne(t => t.Status)
            .WithMany(t => t.Tasks)
            .HasForeignKey(d => d.StatusId)
            .HasConstraintName("FK_Task_Status_StatusId");

        builder.HasOne(t => t.Tenant)
            .WithMany(t => t.Tasks)
            .HasForeignKey(d => d.TenantId)
            .HasConstraintName("FK_Task_Tenant_TenantId");

        builder.HasOne(t => t.AssignedUser)
            .WithMany(t => t.AssignedTasks)
            .HasForeignKey(d => d.AssignedId)
            .HasConstraintName("FK_Task_User_AssignedId");

        #endregion
    }

    #region Generated Constants
    /// <summary>
    /// Contains table mapping constants for <see cref="Tracker.Split.Core.Data.Entities.Task" />.
    /// </summary>
    public readonly struct Table
    {
        /// <summary>
        /// The database schema name for <see cref="Tracker.Split.Core.Data.Entities.Task" />.
        /// </summary>
        public const string Schema = "dbo";
        /// <summary>
        /// The database table name for <see cref="Tracker.Split.Core.Data.Entities.Task" />.
        /// </summary>
        public const string Name = "Task";
        /// <summary>
        /// The temporal history table schema name for <see cref="Tracker.Split.Core.Data.Entities.Task" />.
        /// </summary>
        public const string HistorySchema = "History";
        /// <summary>
        /// The temporal history table name for <see cref="Tracker.Split.Core.Data.Entities.Task" />.
        /// </summary>
        public const string HistoryTable = "Task";
    }

    /// <summary>
    /// Contains column name constants for <see cref="Tracker.Split.Core.Data.Entities.Task" /> properties.
    /// </summary>
    public readonly struct Columns
    {
        /// <summary>
        /// The <c>Id</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.Id" />.
        /// </summary>
        public const string Id = "Id";
        /// <summary>
        /// The <c>StatusId</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.StatusId" />.
        /// </summary>
        public const string StatusId = "StatusId";
        /// <summary>
        /// The <c>PriorityId</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.PriorityId" />.
        /// </summary>
        public const string PriorityId = "PriorityId";
        /// <summary>
        /// The <c>Title</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.Title" />.
        /// </summary>
        public const string Title = "Title";
        /// <summary>
        /// The <c>Description</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.Description" />.
        /// </summary>
        public const string Description = "Description";
        /// <summary>
        /// The <c>StartDate</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.StartDate" />.
        /// </summary>
        public const string StartDate = "StartDate";
        /// <summary>
        /// The <c>DueDate</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.DueDate" />.
        /// </summary>
        public const string DueDate = "DueDate";
        /// <summary>
        /// The <c>CompleteDate</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.CompleteDate" />.
        /// </summary>
        public const string CompleteDate = "CompleteDate";
        /// <summary>
        /// The <c>AssignedId</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.AssignedId" />.
        /// </summary>
        public const string AssignedId = "AssignedId";
        /// <summary>
        /// The <c>TenantId</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.TenantId" />.
        /// </summary>
        public const string TenantId = "TenantId";
        /// <summary>
        /// The <c>Created</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.Created" />.
        /// </summary>
        public const string Created = "Created";
        /// <summary>
        /// The <c>CreatedBy</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.CreatedBy" />.
        /// </summary>
        public const string CreatedBy = "CreatedBy";
        /// <summary>
        /// The <c>Updated</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.Updated" />.
        /// </summary>
        public const string Updated = "Updated";
        /// <summary>
        /// The <c>UpdatedBy</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.UpdatedBy" />.
        /// </summary>
        public const string UpdatedBy = "UpdatedBy";
        /// <summary>
        /// The <c>RowVersion</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.RowVersion" />.
        /// </summary>
        public const string RowVersion = "RowVersion";
        /// <summary>
        /// The <c>PeriodStart</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.PeriodStart" />.
        /// </summary>
        public const string PeriodStart = "PeriodStart";
        /// <summary>
        /// The <c>PeriodEnd</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Task.PeriodEnd" />.
        /// </summary>
        public const string PeriodEnd = "PeriodEnd";
    }
    #endregion
}
