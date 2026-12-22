using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IMoviesService
    {
        Task<IEnumerable<Movie>> GetAll();
        Task<IEnumerable<Movie>> Filter(string searchString);
        Task<Movie> GetById(int id);
        void Add(Movie movie);
        Task<Movie> Update(int Id, Movie newMovie);
        Task Delete(int Id);
    }
}