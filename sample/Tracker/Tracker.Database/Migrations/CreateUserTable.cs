using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121807)]
public class CreateUserTable : Migration
{
    public override void Up()
    {
        Create.Table("User")
            .InSchema("dbo")

            .WithColumn("Id")
                .AsGuid()
                .NotNullable()
                .PrimaryKey()
                .WithDefault(SystemMethods.NewSequentialId)

            .WithColumn("EmailAddress")
                .AsString(256)
                .NotNullable()

            .WithColumn("IsEmailAddressConfirmed")
                .AsBoolean()
                .NotNullable()
                .WithDefaultValue(false)

            .WithColumn("DisplayName")
                .AsString(256)
                .NotNullable()

            .WithColumn("PasswordHash")
                .AsString(int.MaxValue)
                .Nullable()

            .WithColumn("ResetHash")
                .AsString(int.MaxValue)
                .Nullable()

            .WithColumn("InviteHash")
                .AsString(int.MaxValue)
                .Nullable()

            .WithColumn("AccessFailedCount")
                .AsInt32()
                .NotNullable()
                .WithDefaultValue(0)

            .WithColumn("LockoutEnabled")
                .AsBoolean()
                .NotNullable()
                .WithDefaultValue(false)

            .WithColumn("LockoutEnd")
                .AsDateTimeOffset()
                .Nullable()

            .WithColumn("LastLogin")
                .AsDateTimeOffset()
                .Nullable()

            .WithColumn("IsDeleted")
                .AsBoolean()
                .NotNullable()
                .WithDefaultValue(false)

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

        Create.Index("UX_User_EmailAddress")
            .OnTable("User")
            .InSchema("dbo")
            .OnColumn("EmailAddress").Ascending()
            .WithOptions().Unique();
    }

    public override void Down()
    {
        Delete.Table("User").InSchema("dbo");
    }
}
