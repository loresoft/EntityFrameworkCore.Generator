using FluentMigrator;

namespace Tracker.PostgreSQL.Database.Migrations;

[Migration(2026121801)]
public class CreateTrackerSchema : Migration
{
    public override void Up()
    {
        Execute.EmbeddedScript("Script001.Tracker.Schema.sql");
    }

    public override void Down()
    {

    }
}
