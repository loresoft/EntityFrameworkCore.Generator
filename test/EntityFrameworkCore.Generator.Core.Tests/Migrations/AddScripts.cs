using FluentMigrator;

namespace EntityFrameworkCore.Generator.Core.Tests.Migrations;

// run without a transaction since the scripts include server level statements (CREATE LOGIN)
[Migration(2026121801, TransactionBehavior.None)]
public class AddScripts : Migration
{
    public override void Up()
    {
        var names = GetType().Assembly
            .GetManifestResourceNames()
            .Where(name => name.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .Order(StringComparer.Ordinal);

        foreach (var name in names)
            Execute.EmbeddedScript(name);
    }

    public override void Down()
    {

    }
}
