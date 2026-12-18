using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121810)]
public class CreateUserLoginTable : Migration
{
    public override void Up()
    {
        Create.Table("UserLogin")
            .InSchema("dbo")

            .WithColumn("Id")
                .AsGuid()
                .NotNullable()
                .PrimaryKey()
                .WithDefault(SystemMethods.NewSequentialId)

            .WithColumn("EmailAddress")
                .AsString(256)
                .NotNullable()

            .WithColumn("UserId")
                .AsGuid()
                .Nullable()

            .WithColumn("UserAgent")
                .AsString(int.MaxValue)
                .Nullable()

            .WithColumn("Browser")
                .AsString(256)
                .Nullable()

            .WithColumn("OperatingSystem")
                .AsString(256)
                .Nullable()

            .WithColumn("DeviceFamily")
                .AsString(256)
                .Nullable()

            .WithColumn("DeviceBrand")
                .AsString(256)
                .Nullable()

            .WithColumn("DeviceModel")
                .AsString(256)
                .Nullable()

            .WithColumn("IpAddress")
                .AsString(50)
                .Nullable()

            .WithColumn("IsSuccessful")
                .AsBoolean()
                .NotNullable()
                .WithDefaultValue(false)

            .WithColumn("FailureMessage")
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

        Create.ForeignKey("FK_UserLogin_User_UserId")
            .FromTable("UserLogin").InSchema("dbo").ForeignColumn("UserId")
            .ToTable("User").InSchema("dbo").PrimaryColumn("Id");

        Create.Index("IX_UserLogin_EmailAddress")
            .OnTable("UserLogin")
            .InSchema("dbo")
            .OnColumn("EmailAddress").Ascending();

        Create.Index("IX_UserLogin_UserId")
            .OnTable("UserLogin")
            .InSchema("dbo")
            .OnColumn("UserId").Ascending();
    }

    public override void Down()
    {
        Delete.Table("UserLogin").InSchema("dbo");
    }
}
