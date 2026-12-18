using FluentMigrator;

namespace Tracker.PostgreSQL.Database.Migrations;

[Migration(2026121802)]
public class InsertTrackerData : Migration
{
    public override void Up()
    {
        Execute.EmbeddedScript("Script002.Tracker.Data.sql");
    }

    public override void Down()
    {

    }
}
