using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<User> Users => Set<User>();
    public DbSet<TicketStatus> TicketStatuses => Set<TicketStatus>();
    public DbSet<SiteKind> SiteKinds => Set<SiteKind>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // --- СПРАВОЧНИКИ ---
    modelBuilder.Entity<TicketStatus>(e => {
        e.ToTable("ticket_statuses");
        e.HasKey(x => x.Id).HasName("ticket_statuses_pkey");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
    });

    modelBuilder.Entity<SiteKind>(e => {
        e.ToTable("site_kinds");
        e.HasKey(x => x.Id).HasName("site_kinds_pkey");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
    });

    modelBuilder.Entity<UserRole>(e => {
        e.ToTable("user_roles");
        e.HasKey(x => x.Id).HasName("user_roles_pkey");
        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
    });

    // --- ОСНОВНЫЕ ТАБЛИЦЫ ---
    modelBuilder.Entity<Ticket>(e =>
    {
        e.ToTable("tickets");
        e.HasKey(t => t.Id).HasName("tickets_pkey");
        e.Property(t => t.Id).HasColumnName("id");
        e.Property(t => t.Number).HasColumnName("number").HasMaxLength(16).IsRequired();
        e.Property(t => t.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
        e.Property(t => t.Description).HasColumnName("description").HasMaxLength(500);
        
        // МЕНЯЕМ STATUS НА STATUS_ID
        e.Property(t => t.StatusId).HasColumnName("status_id");
        
        e.Property(t => t.SiteId).HasColumnName("site_id");
        e.Property(t => t.CreatedByUserId).HasColumnName("created_by_user_id");
        e.Property(t => t.AssigneeUserId).HasColumnName("assignee_user_id");
        e.Property(t => t.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        e.Property(t => t.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

        e.HasIndex(t => t.Number).IsUnique().HasDatabaseName("tickets_number_key");
        e.HasIndex(t => t.StatusId).HasDatabaseName("tickets_status_id_idx");
        e.HasIndex(t => t.SiteId).HasDatabaseName("tickets_site_id_idx");
        e.HasIndex(t => t.CreatedByUserId).HasDatabaseName("tickets_created_by_user_id_idx");
        e.HasIndex(t => t.AssigneeUserId).HasDatabaseName("tickets_assignee_user_id_idx");

        // Связи
        e.HasOne(t => t.Status).WithMany().HasForeignKey(t => t.StatusId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(t => t.Site).WithMany().HasForeignKey(t => t.SiteId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(t => t.CreatedByUser).WithMany().HasForeignKey(t => t.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(t => t.AssigneeUser).WithMany().HasForeignKey(t => t.AssigneeUserId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
    });

    modelBuilder.Entity<Site>(e =>
    {
        e.ToTable("sites");
        e.HasKey(s => s.Id).HasName("sites_pkey");
        e.Property(s => s.Id).HasColumnName("id");
        e.Property(s => s.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        
        // МЕНЯЕМ KIND НА KIND_ID
        e.Property(s => s.KindId).HasColumnName("kind_id");
        
        e.Property(s => s.Serial).HasColumnName("serial").HasMaxLength(30).IsRequired();
        e.HasIndex(s => s.Serial).IsUnique().HasDatabaseName("sites_serial_key");
        
        e.HasOne(s => s.Kind).WithMany().HasForeignKey(s => s.KindId).OnDelete(DeleteBehavior.Restrict);
    });

    modelBuilder.Entity<User>(e =>
    {
        e.ToTable("users");
        e.HasKey(u => u.Id).HasName("users_pkey");
        e.Property(u => u.Id).HasColumnName("id");
        e.Property(u => u.FullName).HasColumnName("full_name").HasMaxLength(100).IsRequired();
        
        // МЕНЯЕМ ROLE НА ROLE_ID
        e.Property(u => u.RoleId).HasColumnName("role_id");
        
        e.Property(u => u.Username).HasColumnName("username").HasMaxLength(50).IsRequired();
        e.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(60).IsRequired();
        e.HasIndex(u => u.Username).IsUnique().HasDatabaseName("users_username_key");
        
        e.HasOne(u => u.Role).WithMany().HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Restrict);
    });
}
}