using cinemaTickets.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Actor_Movie> Actors_Movies => Set<Actor_Movie>();
    public DbSet<Cinema> Cinemas => Set<Cinema>();
    public DbSet<Producer> Producers => Set<Producer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Share CLR properties, not a database inheritance hierarchy.
        modelBuilder.Entity<Actor>().HasBaseType((Type?)null).ToTable("Actors");
        modelBuilder.Entity<Producer>().HasBaseType((Type?)null).ToTable("Producers");
        modelBuilder.Entity<Movie>().Property(m => m.Price).HasPrecision(10, 2);
        modelBuilder.Entity<Actor_Movie>().HasKey(am => new { am.ActorId, am.MovieId });
        modelBuilder.Entity<Actor_Movie>().HasOne(am => am.Movie)
            .WithMany(m => m.Actors_Movies).HasForeignKey(am => am.MovieId);
        modelBuilder.Entity<Actor_Movie>().HasOne(am => am.Actor)
            .WithMany(a => a.Actors_Movies).HasForeignKey(am => am.ActorId);
    }
}
