using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121808)]
public class CreateTaskTable : Migration
{
    public override void Up()
    {
        Create.Table("Task")
            .InSchema("dbo")

            .WithColumn("Id")
                .AsGuid()
                .NotNullable()
                .PrimaryKey()
                .WithDefault(SystemMethods.NewSequentialId)

            .WithColumn("StatusId")
                .AsInt32()
                .NotNullable()

            .WithColumn("PriorityId")
                .AsInt32()
                .Nullable()

            .WithColumn("Title")
                .AsString(255)
                .NotNullable()

            .WithColumn("Description")
                .AsString(int.MaxValue)
                .Nullable()

            .WithColumn("StartDate")
                .AsDateTimeOffset()
                .Nullable()

            .WithColumn("DueDate")
                .AsDateTimeOffset()
                .Nullable()

            .WithColumn("CompleteDate")
                .AsDateTimeOffset()
                .Nullable()

            .WithColumn("AssignedId")
                .AsGuid()
                .Nullable()

            .WithColumn("TenantId")
                .AsGuid()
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

        // FluentMigrator has no fluent support for system-versioned temporal tables
        Execute.Sql("""
            ALTER TABLE [dbo].[Task] ADD
                [PeriodStart] DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL CONSTRAINT [DF_Task_PeriodStart] DEFAULT (SYSUTCDATETIME()),
                [PeriodEnd] DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL CONSTRAINT [DF_Task_PeriodEnd] DEFAULT ('9999-12-31 23:59:59.9999999'),
                PERIOD FOR SYSTEM_TIME ([PeriodStart], [PeriodEnd]);
            """);

        Execute.Sql("""
            ALTER TABLE [dbo].[Task] SET
            (
                SYSTEM_VERSIONING = ON
                (
                    HISTORY_TABLE = [History].[Task],
                    HISTORY_RETENTION_PERIOD = 1 YEARS,
                    DATA_CONSISTENCY_CHECK = ON
                )
            );
            """);

        Create.ForeignKey("FK_Task_Priority_PriorityId")
            .FromTable("Task").InSchema("dbo").ForeignColumn("PriorityId")
            .ToTable("Priority").InSchema("dbo").PrimaryColumn("Id");

        Create.ForeignKey("FK_Task_Status_StatusId")
            .FromTable("Task").InSchema("dbo").ForeignColumn("StatusId")
            .ToTable("Status").InSchema("dbo").PrimaryColumn("Id");

        Create.ForeignKey("FK_Task_User_AssignedId")
            .FromTable("Task").InSchema("dbo").ForeignColumn("AssignedId")
            .ToTable("User").InSchema("dbo").PrimaryColumn("Id");

        Create.ForeignKey("FK_Task_Tenant_TenantId")
            .FromTable("Task").InSchema("dbo").ForeignColumn("TenantId")
            .ToTable("Tenant").InSchema("dbo").PrimaryColumn("Id");

        Create.Index("IX_Task_AssignedId")
            .OnTable("Task")
            .InSchema("dbo")
            .OnColumn("AssignedId").Ascending();

        Create.Index("IX_Task_PriorityId")
            .OnTable("Task")
            .InSchema("dbo")
            .OnColumn("PriorityId").Ascending();

        Create.Index("IX_Task_StatusId")
            .OnTable("Task")
            .InSchema("dbo")
            .OnColumn("StatusId").Ascending();

        Create.Index("IX_Task_TenantId")
            .OnTable("Task")
            .InSchema("dbo")
            .OnColumn("TenantId").Ascending();
    }

    public override void Down()
    {
        Execute.Sql("ALTER TABLE [dbo].[Task] SET (SYSTEM_VERSIONING = OFF);");

        Delete.Table("Task").InSchema("History");
        Delete.Table("Task").InSchema("dbo");
    }
}
