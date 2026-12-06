using Microsoft.EntityFrameworkCore;

public class JopaDbContext : DbContext
{
    public JopaDbContext(DbContextOptions<JopaDbContext> options) : base(options) { }
    public DbSet<Jopa> Jopas => Set<Jopa>();
}