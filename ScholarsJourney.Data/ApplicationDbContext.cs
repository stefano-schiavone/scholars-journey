using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public DbSet<User> User { get; set; } = null!;
    public DbSet<Session> Session { get; set; } = null!;
    public DbSet<Subject> Subject { get; set; } = null!;
    public DbSet<Milestone> Milestone { get; set; } = null!;
    public DbSet<Accolade> Accolade { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            "Server=mssqlstud.fhict.local;Database=dbi558150_sjourney;User Id=dbi558150_sjourney;Password=12345;TrustServerCertificate=True;"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User → Subject: Delete subjects when user is deleted
        modelBuilder
            .Entity<Subject>()
            .HasOne(s => s.User)
            .WithMany(u => u.Subjects)
            .HasForeignKey(s => s.UserID)
            .OnDelete(DeleteBehavior.Cascade);

        // Subject → Session: Delete sessions when subject is deleted
        modelBuilder
            .Entity<Session>()
            .HasOne(s => s.Subject)
            .WithMany(sub => sub.Sessions)
            .HasForeignKey(s => s.SubjectID)
            .OnDelete(DeleteBehavior.Cascade);

        // Subject → Accolade (1:1): Delete accolade when subject is deleted
        modelBuilder
            .Entity<Accolade>()
            .HasOne(a => a.Subject)
            .WithOne(s => s.Accolade)
            .HasForeignKey<Accolade>(a => a.SubjectID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
