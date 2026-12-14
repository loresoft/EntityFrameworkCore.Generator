using EntityFrameworkCore.Generator.Parsing;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace EntityFrameworkCore.Generator.Core.Tests.Parsing;

public class MappingParserTests
{
    [Fact]
    public void ParseCodeResolvesGeneratedConstants()
    {
        var parser = new MappingParser(NullLoggerFactory.Instance);

        var source = """
            using Microsoft.EntityFrameworkCore;
            using Microsoft.EntityFrameworkCore.Metadata.Builders;

            namespace Tracker.Data.Mapping;

            public class TaskMap
                : IEntityTypeConfiguration<Tracker.Data.Entities.Task>
            {
                public void Configure(EntityTypeBuilder<Tracker.Data.Entities.Task> builder)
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
                        .HasColumnType("int");

                    builder.Property(t => t.TaskTitle)
                        .IsRequired()
                        .HasColumnName(TaskMap.Columns.TaskTitle)
                        .HasColumnType("nvarchar(255)")
                        .HasMaxLength(255);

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
                    public const string TaskTitle = "Title";
                    public const string PeriodStart = "ValidFrom";
                    public const string PeriodEnd = "ValidTo";
                }
                #endregion
            }
            """;

        var result = parser.ParseCode(source);

        Assert.NotNull(result);
        Assert.Equal("TaskMap", result.MappingClass);
        Assert.Equal("Task", result.EntityClass);

        // the temporal ToTable lambda must not overwrite the table name with the history table
        Assert.Equal("Task", result.TableName);
        Assert.Equal("dbo", result.TableSchema);

        Assert.Contains(result.Properties, p => p.ColumnName == "Id" && p.PropertyName == "Id");
        Assert.Contains(result.Properties, p => p.ColumnName == "Title" && p.PropertyName == "TaskTitle");
        Assert.Contains(result.Properties, p => p.ColumnName == "ValidFrom" && p.PropertyName == "PeriodStart");
        Assert.Contains(result.Properties, p => p.ColumnName == "ValidTo" && p.PropertyName == "PeriodEnd");

        var relationship = Assert.Single(result.Relationships);
        Assert.Equal("FK_Task_Status_StatusId", relationship.RelationshipName);
        Assert.Equal("Status", relationship.PropertyName);
    }

    [Fact]
    public void ParseCodeSupportsStringLiterals()
    {
        var parser = new MappingParser(NullLoggerFactory.Instance);

        var source = """
            namespace Tracker.Data.Mapping
            {
                public partial class TaskMap
                    : IEntityTypeConfiguration<Tracker.Data.Entities.Task>
                {
                    public void Configure(EntityTypeBuilder<Tracker.Data.Entities.Task> builder)
                    {
                        builder.ToTable("Task", "dbo");

                        builder
                            .ToTable(tableBuilder => tableBuilder
                                .IsTemporal(temporalBuilder =>
                                {
                                    temporalBuilder
                                        .UseHistoryTable("TaskHistory", "History");
                                    temporalBuilder
                                        .HasPeriodStart("PeriodStart")
                                        .HasColumnName("PeriodStart");
                                    temporalBuilder
                                        .HasPeriodEnd("PeriodEnd")
                                        .HasColumnName("PeriodEnd");
                                })
                            );

                        builder.HasKey(t => t.Id);

                        builder.Property(t => t.Id)
                            .IsRequired()
                            .HasColumnName("Id")
                            .HasColumnType("int");

                        builder.Property(t => t.TaskTitle)
                            .HasColumnName("Title");
                    }
                }
            }
            """;

        var result = parser.ParseCode(source);

        Assert.NotNull(result);
        Assert.Equal("Task", result.TableName);
        Assert.Equal("dbo", result.TableSchema);

        Assert.Equal(2, result.Properties.Count);
        Assert.Contains(result.Properties, p => p.ColumnName == "Id" && p.PropertyName == "Id");
        Assert.Contains(result.Properties, p => p.ColumnName == "Title" && p.PropertyName == "TaskTitle");
    }

    [Fact]
    public void ParseCodeViewWithoutSchema()
    {
        var parser = new MappingParser(NullLoggerFactory.Instance);

        var source = """
            public class TaskSummaryMap
                : IEntityTypeConfiguration<TaskSummary>
            {
                public void Configure(EntityTypeBuilder<TaskSummary> builder)
                {
                    builder.ToView(Table.Name);

                    builder.Property(t => t.Total)
                        .HasColumnName(Columns.Total);
                }

                public readonly struct Table
                {
                    public const string Name = "vw_TaskSummary";
                }

                public readonly struct Columns
                {
                    public const string Total = "TotalCount";
                }
            }
            """;

        var result = parser.ParseCode(source);

        Assert.NotNull(result);
        Assert.Equal("vw_TaskSummary", result.TableName);
        Assert.Null(result.TableSchema);

        var property = Assert.Single(result.Properties);
        Assert.Equal("TotalCount", property.ColumnName);
        Assert.Equal("Total", property.PropertyName);
    }
}
