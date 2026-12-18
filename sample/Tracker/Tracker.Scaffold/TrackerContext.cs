using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Tracker.Scaffold;

public partial class TrackerContext : DbContext
{
    public TrackerContext()
    {
    }

    public TrackerContext(DbContextOptions<TrackerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Audit> Audits { get; set; }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<TaskExtended> TaskExtendeds { get; set; }

    public virtual DbSet<Tenant> Tenants { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserLogin> UserLogins { get; set; }

    public virtual DbSet<VersionInfo> VersionInfos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=(local);Initial Catalog=Tracker;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Audit>(entity =>
        {
            entity.ToTable("Audit");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())", "DF_Audit_Id");
            entity.Property(e => e.Created).HasDefaultValueSql("(sysutcdatetime())", "DF_Audit_Created");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Updated).HasDefaultValueSql("(sysutcdatetime())", "DF_Audit_Updated");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.ToTable("Priority");

            entity.Property(e => e.Created).HasDefaultValueSql("(sysutcdatetime())", "DF_Priority_Created");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Priority_IsActive");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Updated).HasDefaultValueSql("(sysutcdatetime())", "DF_Priority_Updated");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Role");

            entity.HasIndex(e => e.Name, "UX_Role_Name").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())", "DF_Role_Id");
            entity.Property(e => e.Created).HasDefaultValueSql("(sysutcdatetime())", "DF_Role_Created");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Updated).HasDefaultValueSql("(sysutcdatetime())", "DF_Role_Updated");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.ToTable("Status");

            entity.Property(e => e.Created).HasDefaultValueSql("(sysutcdatetime())", "DF_Status_Created");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Status_IsActive");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Updated).HasDefaultValueSql("(sysutcdatetime())", "DF_Status_Updated");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity
                .ToTable("Task")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("Task", "History");
                        ttb
                            .HasPeriodStart("PeriodStart")
                            .HasColumnName("PeriodStart");
                        ttb
                            .HasPeriodEnd("PeriodEnd")
                            .HasColumnName("PeriodEnd");
                    }));

            entity.HasIndex(e => e.AssignedId, "IX_Task_AssignedId");

            entity.HasIndex(e => e.PriorityId, "IX_Task_PriorityId");

            entity.HasIndex(e => e.StatusId, "IX_Task_StatusId");

            entity.HasIndex(e => e.TenantId, "IX_Task_TenantId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())", "DF_Task_Id");
            entity.Property(e => e.Created).HasDefaultValueSql("(sysutcdatetime())", "DF_Task_Created");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.Updated).HasDefaultValueSql("(sysutcdatetime())", "DF_Task_Updated");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasOne(d => d.Assigned).WithMany(p => p.Tasks).HasForeignKey(d => d.AssignedId);

            entity.HasOne(d => d.Priority).WithMany(p => p.Tasks).HasForeignKey(d => d.PriorityId);

            entity.HasOne(d => d.Status).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Tenant).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<TaskExtended>(entity =>
        {
            entity.HasKey(e => e.TaskId);

            entity.ToTable("TaskExtended");

            entity.Property(e => e.TaskId).ValueGeneratedNever();
            entity.Property(e => e.Browser).HasMaxLength(256);
            entity.Property(e => e.Created).HasDefaultValueSql("(sysutcdatetime())", "DF_TaskExtended_Created");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.OperatingSystem).HasMaxLength(256);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Updated).HasDefaultValueSql("(sysutcdatetime())", "DF_TaskExtended_Updated");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasOne(d => d.Task).WithOne(p => p.TaskExtended)
                .HasForeignKey<TaskExtended>(d => d.TaskId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("Tenant");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())", "DF_Tenant_Id");
            entity.Property(e => e.Created).HasDefaultValueSql("(sysutcdatetime())", "DF_Tenant_Created");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Tenant_IsActive");
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Updated).HasDefaultValueSql("(sysutcdatetime())", "DF_Tenant_Updated");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.HasIndex(e => e.EmailAddress, "UX_User_EmailAddress").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())", "DF_User_Id");
            entity.Property(e => e.Created).HasDefaultValueSql("(sysutcdatetime())", "DF_User_Created");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.DisplayName).HasMaxLength(256);
            entity.Property(e => e.EmailAddress).HasMaxLength(256);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Updated).HasDefaultValueSql("(sysutcdatetime())", "DF_User_Updated");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("UserRole");
                        j.IndexerProperty<Guid>("UserId");
                        j.IndexerProperty<Guid>("RoleId");
                    });
        });

        modelBuilder.Entity<UserLogin>(entity =>
        {
            entity.ToTable("UserLogin");

            entity.HasIndex(e => e.EmailAddress, "IX_UserLogin_EmailAddress");

            entity.HasIndex(e => e.UserId, "IX_UserLogin_UserId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())", "DF_UserLogin_Id");
            entity.Property(e => e.Browser).HasMaxLength(256);
            entity.Property(e => e.Created).HasDefaultValueSql("(sysutcdatetime())", "DF_UserLogin_Created");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.DeviceBrand).HasMaxLength(256);
            entity.Property(e => e.DeviceFamily).HasMaxLength(256);
            entity.Property(e => e.DeviceModel).HasMaxLength(256);
            entity.Property(e => e.EmailAddress).HasMaxLength(256);
            entity.Property(e => e.FailureMessage).HasMaxLength(256);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.OperatingSystem).HasMaxLength(256);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Updated).HasDefaultValueSql("(sysutcdatetime())", "DF_UserLogin_Updated");
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasOne(d => d.User).WithMany(p => p.UserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<VersionInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("VersionInfo");

            entity.HasIndex(e => e.Version, "UC_Version")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.AppliedOn).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(1024);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
