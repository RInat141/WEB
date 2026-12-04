using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(e =>
        {
            e.ToTable("tickets");
            e.HasKey(t => t.Id).HasName("tickets_pkey");
            e.Property(t => t.Id).HasColumnName("id");
            e.Property(t => t.Number).HasColumnName("number").HasMaxLength(16).IsRequired();
            e.Property(t => t.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
            e.Property(t => t.Description).HasColumnName("description").HasMaxLength(500);
            e.Property(t => t.Status).HasColumnName("status").HasMaxLength(16).IsRequired()
                .HasDefaultValue("New");
            e.Property(t => t.SiteId).HasColumnName("site_id");
            e.Property(t => t.CreatedByUserId).HasColumnName("created_by_user_id");
            e.Property(t => t.AssigneeUserId).HasColumnName("assignee_user_id");
            e.Property(t => t.CreatedAt).HasColumnName("created_at")
                .HasDefaultValueSql("now()");
            e.Property(t => t.UpdatedAt).HasColumnName("updated_at")
                .HasDefaultValueSql("now()");

            // Индексы
            e.HasIndex(t => t.Number).IsUnique().HasDatabaseName("tickets_number_key");
            e.HasIndex(t => t.Status).HasDatabaseName("tickets_status_idx");
            e.HasIndex(t => t.SiteId).HasDatabaseName("tickets_site_id_idx");
            e.HasIndex(t => t.CreatedByUserId).HasDatabaseName("tickets_created_by_user_id_idx");
            e.HasIndex(t => t.AssigneeUserId).HasDatabaseName("tickets_assignee_user_id_idx");
            // CHECK на статус
            e.ToTable(t => t.HasCheckConstraint("tickets_status_check",
                "status IN ('New', 'InProgress', 'Closed', 'Cancelled')"));

            // Связи с Restrict
            e.HasOne(t => t.Site).WithMany()
                .HasForeignKey(t => t.SiteId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.CreatedByUser).WithMany()
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.AssigneeUser).WithMany()
                .HasForeignKey(t => t.AssigneeUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Site>(e =>
        {
            e.ToTable("sites");
            e.HasKey(s => s.Id).HasName("sites_pkey");
            e.Property(s => s.Id).HasColumnName("id");
            e.Property(s => s.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            e.Property(s => s.Kind).HasColumnName("kind").HasMaxLength(30).IsRequired();
            e.Property(s => s.Serial).HasColumnName("serial").HasMaxLength(30).IsRequired();

            // Индекс уникальности серийного номера
            e.HasIndex(s => s.Serial).IsUnique().HasDatabaseName("sites_serial_key");

            // CHECK на вид оборудования
            e.ToTable(t => t.HasCheckConstraint("sites_kind_check",
                "kind IN ('Server', 'PC', 'Laptop', 'Network')"));
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(u => u.Id).HasName("users_pkey");
            e.Property(u => u.Id).HasColumnName("id");
            e.Property(u => u.FullName).HasColumnName("full_name").HasMaxLength(100).IsRequired();
            e.Property(u => u.Role).HasColumnName("role").HasMaxLength(20).IsRequired();
            e.Property(u => u.Username).HasColumnName("username").HasMaxLength(50).IsRequired();
            e.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(60).IsRequired();
            e.HasIndex(u => u.Username).IsUnique().HasDatabaseName("users_username_key");

            // CHECK на роль
            e.ToTable(t => t.HasCheckConstraint("users_role_check",
                "role IN ('Dispatcher', 'Engineer')"));
        });
    }
}