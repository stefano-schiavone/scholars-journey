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
}
