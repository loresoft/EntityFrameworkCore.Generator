using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121811)]
public class CreateUserRoleTable : Migration
{
    public override void Up()
    {
        Create.Table("UserRole")
            .InSchema("dbo")

            .WithColumn("UserId")
                .AsGuid()
                .NotNullable()
                .PrimaryKey()

            .WithColumn("RoleId")
                .AsGuid()
                .NotNullable()
                .PrimaryKey();

        Create.ForeignKey("FK_UserRole_Role_RoleId")
            .FromTable("UserRole").InSchema("dbo").ForeignColumn("RoleId")
            .ToTable("Role").InSchema("dbo").PrimaryColumn("Id");

        Create.ForeignKey("FK_UserRole_User_UserId")
            .FromTable("UserRole").InSchema("dbo").ForeignColumn("UserId")
            .ToTable("User").InSchema("dbo").PrimaryColumn("Id");
    }

    public override void Down()
    {
        Delete.Table("UserRole").InSchema("dbo");
    }
}
