using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public class ProducersService(ApplicationDbContext db, ILogger<ProducersService> logger)
    : EntityService<Producer>(db, logger), IProducersService
{
}
