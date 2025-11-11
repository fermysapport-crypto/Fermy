using Microsoft.EntityFrameworkCore;

namespace Fermy_BackEnd.Models.Data
{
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
        public DbSet<Company> Companies { get; set; }

        public DbSet<ServiceProvider> ServiceProviders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            modelBuilder.Entity<ServiceProvider>()
                .HasOne(sp => sp.User)
                .WithOne(u => u.ServiceProvider)
                .HasForeignKey<ServiceProvider>(sp => sp.UserId)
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
        }
    }
}
