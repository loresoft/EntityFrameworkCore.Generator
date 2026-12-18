using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121802)]
public class CreateAuditTable : Migration
{
    public override void Up()
    {
        Create.Table("Audit")
            .InSchema("dbo")

            .WithColumn("Id")
                .AsGuid()
                .NotNullable()
                .PrimaryKey()
                .WithDefault(SystemMethods.NewSequentialId)

            .WithColumn("Date")
                .AsDateTime()
                .NotNullable()

            .WithColumn("UserId")
                .AsGuid()
                .Nullable()

            .WithColumn("TaskId")
                .AsGuid()
                .Nullable()

            .WithColumn("Content")
                .AsString(int.MaxValue)
                .NotNullable()

            .WithColumn("Username")
                .AsString(50)
                .NotNullable()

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
    }

    public override void Down()
    {
        Delete.Table("Audit").InSchema("dbo");
    }
}
