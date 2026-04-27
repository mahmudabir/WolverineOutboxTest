using Microsoft.EntityFrameworkCore;
using WebApp.Models;
using Wolverine.EntityFrameworkCore;

namespace WebApp.DataAccess;

public class AppDbContext(
    DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Weather> Weathers => Set<Weather>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.MapWolverineEnvelopeStorage("wolverine");

        modelBuilder.Entity<Weather>();
    }
}
