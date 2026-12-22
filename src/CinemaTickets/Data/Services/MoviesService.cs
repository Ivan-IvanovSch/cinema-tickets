using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class MoviesService : IMoviesService
    {
        private readonly ApplicationDbContext _db;

        public MoviesService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Movie>> GetAll()
        {
            var allMovies = await _db.Movies
                .Include(x => x.Cinema)
                .ToListAsync();

            return allMovies;
        }

        public async Task<IEnumerable<Movie>> Filter(string searchString)
        {
            return await _db.Movies
                .Include(m => m.Cinema)
                .Where(m =>
                    (m.Name != null && m.Name.Contains(searchString)) ||
                    (m.Description != null && m.Description.Contains(searchString)))
                .ToListAsync();
        }

        public async void Add(Movie movie)
        {
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
        }

        public async Task Delete(int Id)
        {
            var movie = await _db.Movies.FirstOrDefaultAsync(n => n.Id == Id);

            if (movie is not null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<Movie> GetById(int id)
        {
            var movie = await _db.Movies
                .Include(m => m.Cinema)
                .Include(m => m.Producer)
                .Include(m => m.Actors_Movies)
                    .ThenInclude(am => am.Actor)
                .FirstOrDefaultAsync(m => m.Id == id);

            return movie;
        }

        public async Task<Movie> Update(int Id, Movie newMovie)
        {
            _db.Movies.Update(newMovie);
            _db.SaveChangesAsync();
            return newMovie;
        }
    }
}