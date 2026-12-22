using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public class MoviesService : EntityService<Movie>, IMoviesService
{
    private readonly ApplicationDbContext db;
    private readonly ILogger<MoviesService> logger;

    public MoviesService(ApplicationDbContext db, ILogger<MoviesService> logger) : base(db, logger)
    {
        this.db = db;
        this.logger = logger;
    }

    private IQueryable<Movie> MoviesWithCinema => db.Movies.AsNoTracking().Include(m => m.Cinema);

    public override async Task<IEnumerable<Movie>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await MoviesWithCinema.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Movie>> FilterAsync(string searchString, CancellationToken cancellationToken = default)
    {
        var query = MoviesWithCinema;
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var s = searchString.Trim();
            query = query.Where(m => (m.Name != null && m.Name.Contains(s))
                || (m.Description != null && m.Description.Contains(s)));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public override Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return MoviesWithCinema.Include(m => m.Producer)
            .Include(m => m.Actors_Movies).ThenInclude(am => am.Actor)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public override async Task<bool> UpdateAsync(int id, Movie entity, CancellationToken cancellationToken = default)
    {
        var existing = await db.Movies.Include(m => m.Actors_Movies)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (existing is null)
            return false;

        entity.Id = id;
        db.Entry(existing).CurrentValues.SetValues(entity);
        var selectedIds = entity.Actors_Movies.Select(am => am.ActorId).ToHashSet();
        foreach (var link in existing.Actors_Movies.Where(am => !selectedIds.Contains(am.ActorId)).ToList())
            db.Actors_Movies.Remove(link);

        var existingIds = existing.Actors_Movies.Select(am => am.ActorId).ToHashSet();
        foreach (var actorId in selectedIds.Except(existingIds))
            existing.Actors_Movies.Add(new Actor_Movie { ActorId = actorId, MovieId = id });

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Updated movie {Id}", id);
        return true;
    }
}
