using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121804)]
public class CreateRoleTable : Migration
{
    public override void Up()
    {
        Create.Table("Role")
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

        Create.Index("UX_Role_Name")
            .OnTable("Role")
            .InSchema("dbo")
            .OnColumn("Name").Ascending()
            .WithOptions().Unique();
    }

    public override void Down()
    {
        Delete.Table("Role").InSchema("dbo");
    }
}
