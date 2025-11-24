using Microsoft.EntityFrameworkCore;
using Fermy_BackEnd.Models.Data;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;

public class DbEntity : DbContext
{
    public DbEntity(DbContextOptions<DbEntity> options)
        : base(options)
    {
    }

    public DbSet<Token> Tokens { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Law> Laws { get; set; }
    public DbSet<Article> Articles { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Feature> Features { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Fermy_BackEnd.Models.Data.ServiceProvider> ServiceProviders { get; set; }
    public DbSet<UsageLog> UsageLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ============================
        // 🔗 العلاقات Relationships
        // ============================

        modelBuilder.Entity<Role>()
            .HasMany(r => r.Permissions)
            .WithMany(p => p.Roles)
            .UsingEntity(j => j.ToTable("RolePermissions"));

        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.Role_Id)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Conversation>()
            .HasOne(c => c.User)
            .WithMany(u => u.Conversations)
            .HasForeignKey(c => c.User_Id)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Conversation)
            .WithMany(c => c.Messages)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Article>()
            .HasOne(a => a.Law)
            .WithMany(l => l.Articles)
            .HasForeignKey(a => a.LawId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Fermy_BackEnd.Models.Data.ServiceProvider>()
            .HasOne(sp => sp.User)
            .WithOne(u => u.ServiceProvider)
            .HasForeignKey<Fermy_BackEnd.Models.Data.ServiceProvider>(sp => sp.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Company>()
           .HasOne(c => c.Plan)
           .WithMany(p => p.Companies)
           .HasForeignKey(c => c.PlanId)
           .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
           .HasOne(u => u.Company)
           .WithMany(c => c.Users)
           .HasForeignKey(u => u.CompanyId)
           .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Permission>()
            .HasOne(p => p.Feature)
            .WithMany(f => f.Permissions)
            .HasForeignKey(p => p.FeatureId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PlanFeature>()
            .HasKey(pf => new { pf.PlanId, pf.FeatureId });

        modelBuilder.Entity<PlanFeature>()
            .HasOne(pf => pf.Plan)
            .WithMany(p => p.PlanFeatures)
            .HasForeignKey(pf => pf.PlanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PlanFeature>()
            .HasOne(pf => pf.Feature)
            .WithMany(f => f.PlanFeatures)
            .HasForeignKey(pf => pf.FeatureId)
            .OnDelete(DeleteBehavior.Cascade);

        // ========================================
        // ⏱️ تحويل كل DateTime → UTC
        // ========================================

        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
        );

        var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? v.Value.ToUniversalTime() : v,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v
        );

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(new ValueConverter<DateTime, DateTime>(
                        v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
                        v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
                    ));
                }
                else if (property.ClrType == typeof(DateTime?))
                {
                    property.SetValueConverter(new ValueConverter<DateTime?, DateTime?>(
                        v => v.HasValue ?
                             (v.Value.Kind == DateTimeKind.Utc ? v : v.Value.ToUniversalTime()) :
                             v,
                        v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v
                    ));
                }
            }
        }


        base.OnModelCreating(modelBuilder);
    }
}
