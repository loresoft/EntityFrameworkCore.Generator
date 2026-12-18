using FluentMigrator;

namespace Tracker.Database.Migrations;

[Migration(2026121801)]
public class CreateHistorySchema : Migration
{
    public override void Up()
    {
        Create.Schema("History");
    }

    public override void Down()
    {
        Delete.Schema("History");
    }
}
