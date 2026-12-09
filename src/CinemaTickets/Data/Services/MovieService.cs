using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class MovieService:IMoviesService
    {
        private readonly ApplicationDbContext _db;
        public MovieService(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Movie>> GetAll()
        {
            var allMovies = await _db.Movies.Include(x => x.Cinema).ToListAsync();
            return allMovies;
        }
        public void Add(Movie movie)
        {
            _db.Movies.Add(movie);
            _db.SaveChanges();
        }

        public async Task Delete(int Id)
        {
            var movie = await _db.Movies.FirstOrDefaultAsync(n => n.Id == Id);
            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
        }



        public async Task<Movie> GetById(int id)
        {
            var movie = await _db.Movies.FirstOrDefaultAsync(x => x.Id == id);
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
