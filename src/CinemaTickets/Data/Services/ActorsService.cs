using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public class ActorsService(ApplicationDbContext db, ILogger<ActorsService> logger)
    : EntityService<Actor>(db, logger), IActorsService
{
}
