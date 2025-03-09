using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public DbSet<User> User { get; set; }
    public DbSet<Session> Session { get; set; }
    public DbSet<Subject> Subject { get; set; }
    public DbSet<Milestone> Milestone { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Server=mssqlstud.fhict.local;Database=dbi558150_sjourney;User Id=dbi558150_sjourney;Password=12345;TrustServerCertificate=True;");
    }
}
