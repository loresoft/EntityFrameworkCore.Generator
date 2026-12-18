using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121809)]
public class CreateTaskExtendedTable : Migration
{
    public override void Up()
    {
        Create.Table("TaskExtended")
            .InSchema("dbo")

            .WithColumn("TaskId")
                .AsGuid()
                .NotNullable()
                .PrimaryKey()

            .WithColumn("UserAgent")
                .AsString(int.MaxValue)
                .Nullable()

            .WithColumn("Browser")
                .AsString(256)
                .Nullable()

            .WithColumn("OperatingSystem")
                .AsString(256)
                .Nullable()

            .WithColumn("Created")
                .AsDateTimeOffset()
                .NotNullable()
                .WithDefaultValue(RawSql.Insert("SYSUTCDATETIME()"))

            .WithColumn("CreatedBy")
                .AsString(100)
                .Nullable()

            .WithColumn("Updated")
                .AsDateTimeOffset()
                .NotNullable()
                .WithDefaultValue(RawSql.Insert("SYSUTCDATETIME()"))

            .WithColumn("UpdatedBy")
                .AsString(100)
                .Nullable()

            .WithColumn("RowVersion")
                .AsCustom("ROWVERSION")
                .NotNullable();

        Create.ForeignKey("FK_TaskExtended_Task_TaskId")
            .FromTable("TaskExtended").InSchema("dbo").ForeignColumn("TaskId")
            .ToTable("Task").InSchema("dbo").PrimaryColumn("Id");
    }

    public override void Down()
    {
        Delete.Table("TaskExtended").InSchema("dbo");
    }
}
