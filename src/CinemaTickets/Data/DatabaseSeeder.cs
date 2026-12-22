using cinemaTickets.Data.Enums;
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data;

public static class DatabaseSeeder
{
    private const string Placeholder = "/images/placeholder.png";

    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        var cinemas = await db.Cinemas.OrderBy(c => c.Id).ToListAsync(cancellationToken);
        if (cinemas.Count == 0)
        {
            cinemas = Enumerable.Range(1, 5).Select(i => new Cinema
            {
                Name = $"Cinema {i}", Description = $"This is the description of cinema {i}.", Logo = Placeholder
            }).ToList();
            db.Cinemas.AddRange(cinemas);
        }

        var actors = await db.Actors.OrderBy(a => a.Id).ToListAsync(cancellationToken);
        if (actors.Count == 0)
        {
            actors = Enumerable.Range(1, 5).Select(i => new Actor
            {
                FullName = $"Actor {i}", Bio = $"This is the biography of actor {i}.", ProfilePictureURL = Placeholder
            }).ToList();
            db.Actors.AddRange(actors);
        }

        var producers = await db.Producers.OrderBy(p => p.Id).ToListAsync(cancellationToken);
        if (producers.Count == 0)
        {
            producers = Enumerable.Range(1, 5).Select(i => new Producer
            {
                FullName = $"Producer {i}", Bio = $"This is the biography of producer {i}.", ProfilePictureURL = Placeholder
            }).ToList();
            db.Producers.AddRange(producers);
        }

        if (!await db.Movies.AnyAsync(cancellationToken))
        {
            var today = DateTime.Today;
            var samples = new (string Name, MovieCategory Category, decimal Price, int Start, int End, int Cinema, int Producer, int[] Actors)[]
            {
                ("Life", MovieCategory.Documentary, 39.50m, -10, 10, 2, 2, [0, 2]),
                ("The Shawshank Redemption", MovieCategory.Action, 29.50m, 0, 3, 0, 0, [0, 3]),
                ("Ghost", MovieCategory.Horror, 39.50m, 0, 7, 3, 3, [0, 1, 4]),
                ("Race", MovieCategory.Documentary, 39.50m, -10, -5, 0, 1, [1, 2, 3]),
                ("Scoob", MovieCategory.Cartoon, 39.50m, -10, -2, 0, 2, [1, 2, 3, 4]),
                ("Cold Soles", MovieCategory.Drama, 39.50m, 3, 20, 0, 4, [2, 3, 4])
            };

            foreach (var sample in samples)
            {
                var movie = new Movie
                {
                    Name = sample.Name, Description = $"This is the {sample.Name} movie description.",
                    ImageURL = Placeholder, Price = sample.Price, MovieCategory = sample.Category,
                    StartDate = today.AddDays(sample.Start), EndDate = today.AddDays(sample.End),
                    Cinema = cinemas[sample.Cinema % cinemas.Count],
                    Producer = producers[sample.Producer % producers.Count]
                };
                movie.Actors_Movies = sample.Actors.Where(i => i < actors.Count)
                    .Select(i => new Actor_Movie { Actor = actors[i], Movie = movie }).ToList();
                db.Movies.Add(movie);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
