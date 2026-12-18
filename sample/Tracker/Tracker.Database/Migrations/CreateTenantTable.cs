using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121806)]
public class CreateTenantTable : Migration
{
    public override void Up()
    {
        Create.Table("Tenant")
            .InSchema("dbo")

            .WithColumn("Id")
                .AsGuid()
                .NotNullable()
                .PrimaryKey()
                .WithDefault(SystemMethods.NewSequentialId)

            .WithColumn("Name")
                .AsString(256)
                .NotNullable()

            .WithColumn("Description")
                .AsString(int.MaxValue)
                .Nullable()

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
        Delete.Table("Tenant").InSchema("dbo");
    }
}
