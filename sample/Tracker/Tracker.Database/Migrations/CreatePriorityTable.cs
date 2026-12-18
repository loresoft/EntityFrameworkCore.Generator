using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121803)]
public class CreatePriorityTable : Migration
{
    public override void Up()
    {
        Create.Table("Priority")
            .InSchema("dbo")

            .WithColumn("Id")
                .AsInt32()
                .NotNullable()
                .PrimaryKey()
                .Identity()

            .WithColumn("Name")
                .AsString(100)
                .NotNullable()

            .WithColumn("Description")
                .AsString(255)
                .Nullable()

            .WithColumn("DisplayOrder")
                .AsInt32()
                .NotNullable()
                .WithDefaultValue(0)

            .WithColumn("IsActive")
                .AsBoolean()
                .NotNullable()
                .WithDefaultValue(true)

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
        Delete.Table("Priority").InSchema("dbo");
    }
}
