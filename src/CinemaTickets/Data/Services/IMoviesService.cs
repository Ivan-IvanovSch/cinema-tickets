using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public interface IMoviesService : IEntityService<Movie>
{
    Task<IEnumerable<Movie>> FilterAsync(string searchString, CancellationToken cancellationToken = default);
}
