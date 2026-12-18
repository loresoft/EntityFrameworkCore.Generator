using FluentMigrator;
using FluentMigrator.SqlServer;

namespace Tracker.Database.Migrations;

[Migration(2026121812)]
public class InsertTrackerData : Migration
{
    public override void Up()
    {
        Insert.IntoTable("Priority").InSchema("dbo")
            .WithIdentityInsert()
            .Row(new { Id = 1, Name = "High", Description = "High Priority", DisplayOrder = 1, IsActive = true })
            .Row(new { Id = 2, Name = "Normal", Description = "Normal Priority", DisplayOrder = 2, IsActive = true })
            .Row(new { Id = 3, Name = "Low", Description = "Low Priority", DisplayOrder = 3, IsActive = true });

        Insert.IntoTable("Status").InSchema("dbo")
            .WithIdentityInsert()
            .Row(new { Id = 1, Name = "Not Started", Description = "Not Starated", DisplayOrder = 1, IsActive = true })
            .Row(new { Id = 2, Name = "In Progress", Description = "In Progress", DisplayOrder = 2, IsActive = true })
            .Row(new { Id = 3, Name = "Completed", Description = "Completed", DisplayOrder = 3, IsActive = true })
            .Row(new { Id = 4, Name = "Blocked", Description = "Blocked", DisplayOrder = 4, IsActive = true })
            .Row(new { Id = 5, Name = "Deferred", Description = "Deferred", DisplayOrder = 5, IsActive = true })
            .Row(new { Id = 6, Name = "Done", Description = "Done", DisplayOrder = 6, IsActive = true });

        Insert.IntoTable("Tenant").InSchema("dbo")
            .Row(new { Id = new Guid("dcfe9e3a-fd59-ec11-a3bb-ec63d7421bc9"), Name = "Galactica", Description = "Battlestar Galactica", IsActive = true });

        Insert.IntoTable("User").InSchema("dbo")
            .Row(new { Id = new Guid("83507c95-0744-e811-bd87-f8633fc30ac7"), EmailAddress = "william.adama@battlestar.com", IsEmailAddressConfirmed = true, DisplayName = "William Adama" })
            .Row(new { Id = new Guid("490312a6-0744-e811-bd87-f8633fc30ac7"), EmailAddress = "laura.roslin@battlestar.com", IsEmailAddressConfirmed = true, DisplayName = "Laura Roslin" })
            .Row(new { Id = new Guid("38da04bb-0744-e811-bd87-f8633fc30ac7"), EmailAddress = "kara.thrace@battlestar.com", IsEmailAddressConfirmed = true, DisplayName = "Kara Thrace" })
            .Row(new { Id = new Guid("589d67c6-0744-e811-bd87-f8633fc30ac7"), EmailAddress = "lee.adama@battlestar.com", IsEmailAddressConfirmed = true, DisplayName = "Lee Adama" })
            .Row(new { Id = new Guid("118b84d4-0744-e811-bd87-f8633fc30ac7"), EmailAddress = "gaius.baltar@battlestar.com", IsEmailAddressConfirmed = true, DisplayName = "Gaius Baltar" })
            .Row(new { Id = new Guid("fa7515df-0744-e811-bd87-f8633fc30ac7"), EmailAddress = "saul.tigh@battlestar.com", IsEmailAddressConfirmed = true, DisplayName = "Saul Tigh" });

        Insert.IntoTable("Role").InSchema("dbo")
            .Row(new { Id = new Guid("b2d78522-0944-e811-bd87-f8633fc30ac7"), Name = "Administrator", Description = "Administrator" })
            .Row(new { Id = new Guid("b3d78522-0944-e811-bd87-f8633fc30ac7"), Name = "Manager", Description = "Manager" })
            .Row(new { Id = new Guid("acbffa29-0944-e811-bd87-f8633fc30ac7"), Name = "Member", Description = "Member" });
    }

    public override void Down()
    {
        Delete.FromTable("Role").InSchema("dbo")
            .Row(new { Id = new Guid("b2d78522-0944-e811-bd87-f8633fc30ac7") })
            .Row(new { Id = new Guid("b3d78522-0944-e811-bd87-f8633fc30ac7") })
            .Row(new { Id = new Guid("acbffa29-0944-e811-bd87-f8633fc30ac7") });

        Delete.FromTable("User").InSchema("dbo")
            .Row(new { Id = new Guid("83507c95-0744-e811-bd87-f8633fc30ac7") })
            .Row(new { Id = new Guid("490312a6-0744-e811-bd87-f8633fc30ac7") })
            .Row(new { Id = new Guid("38da04bb-0744-e811-bd87-f8633fc30ac7") })
            .Row(new { Id = new Guid("589d67c6-0744-e811-bd87-f8633fc30ac7") })
            .Row(new { Id = new Guid("118b84d4-0744-e811-bd87-f8633fc30ac7") })
            .Row(new { Id = new Guid("fa7515df-0744-e811-bd87-f8633fc30ac7") });

        Delete.FromTable("Tenant").InSchema("dbo")
            .Row(new { Id = new Guid("dcfe9e3a-fd59-ec11-a3bb-ec63d7421bc9") });

        Delete.FromTable("Status").InSchema("dbo")
            .Row(new { Id = 1 })
            .Row(new { Id = 2 })
            .Row(new { Id = 3 })
            .Row(new { Id = 4 })
            .Row(new { Id = 5 })
            .Row(new { Id = 6 });

        Delete.FromTable("Priority").InSchema("dbo")
            .Row(new { Id = 1 })
            .Row(new { Id = 2 })
            .Row(new { Id = 3 });
    }
}
