using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tracker.Split.Core.Data.Mapping;

/// <summary>
/// Configures Entity Framework Core mapping for the <see cref="Tracker.Split.Core.Data.Entities.Audit" /> entity mapped to the <c>dbo.Audit</c> table.
/// </summary>
public class AuditMap
    : IEntityTypeConfiguration<Tracker.Split.Core.Data.Entities.Audit>
{
    /// <summary>
    /// Configures the table, key, property, and relationship mappings for <see cref="Tracker.Split.Core.Data.Entities.Audit" />.
    /// </summary>
    /// <param name="builder">The builder used to configure <see cref="Tracker.Split.Core.Data.Entities.Audit" />.</param>
    public void Configure(EntityTypeBuilder<Tracker.Split.Core.Data.Entities.Audit> builder)
    {
        #region Generated Configure
        // table
        builder.ToTable(Table.Name, Table.Schema);

        // key
        builder.HasKey(t => t.Id);

        // properties
        builder.Property(t => t.Id)
            .IsRequired()
            .HasColumnName(Columns.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("(newsequentialid())");

        builder.Property(t => t.Date)
            .IsRequired()
            .HasColumnName(Columns.Date)
            .HasColumnType("datetime");

        builder.Property(t => t.UserId)
            .HasColumnName(Columns.UserId)
            .HasColumnType("uniqueidentifier");

        builder.Property(t => t.TaskId)
            .HasColumnName(Columns.TaskId)
            .HasColumnType("uniqueidentifier");

        builder.Property(t => t.Content)
            .IsRequired()
            .HasColumnName(Columns.Content)
            .HasColumnType("nvarchar(max)");

        builder.Property(t => t.Username)
            .IsRequired()
            .HasColumnName(Columns.Username)
            .HasColumnType("nvarchar(50)")
            .HasMaxLength(50);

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

        // relationships
        #endregion
    }

    #region Generated Constants
    /// <summary>
    /// Contains table mapping constants for <see cref="Tracker.Split.Core.Data.Entities.Audit" />.
    /// </summary>
    public readonly struct Table
    {
        /// <summary>
        /// The database schema name for <see cref="Tracker.Split.Core.Data.Entities.Audit" />.
        /// </summary>
        public const string Schema = "dbo";
        /// <summary>
        /// The database table name for <see cref="Tracker.Split.Core.Data.Entities.Audit" />.
        /// </summary>
        public const string Name = "Audit";
    }

    /// <summary>
    /// Contains column name constants for <see cref="Tracker.Split.Core.Data.Entities.Audit" /> properties.
    /// </summary>
    public readonly struct Columns
    {
        /// <summary>
        /// The <c>Id</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.Id" />.
        /// </summary>
        public const string Id = "Id";
        /// <summary>
        /// The <c>Date</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.Date" />.
        /// </summary>
        public const string Date = "Date";
        /// <summary>
        /// The <c>UserId</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.UserId" />.
        /// </summary>
        public const string UserId = "UserId";
        /// <summary>
        /// The <c>TaskId</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.TaskId" />.
        /// </summary>
        public const string TaskId = "TaskId";
        /// <summary>
        /// The <c>Content</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.Content" />.
        /// </summary>
        public const string Content = "Content";
        /// <summary>
        /// The <c>Username</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.Username" />.
        /// </summary>
        public const string Username = "Username";
        /// <summary>
        /// The <c>Created</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.Created" />.
        /// </summary>
        public const string Created = "Created";
        /// <summary>
        /// The <c>CreatedBy</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.CreatedBy" />.
        /// </summary>
        public const string CreatedBy = "CreatedBy";
        /// <summary>
        /// The <c>Updated</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.Updated" />.
        /// </summary>
        public const string Updated = "Updated";
        /// <summary>
        /// The <c>UpdatedBy</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.UpdatedBy" />.
        /// </summary>
        public const string UpdatedBy = "UpdatedBy";
        /// <summary>
        /// The <c>RowVersion</c> column name for <see cref="Tracker.Split.Core.Data.Entities.Audit.RowVersion" />.
        /// </summary>
        public const string RowVersion = "RowVersion";
    }
    #endregion
}
