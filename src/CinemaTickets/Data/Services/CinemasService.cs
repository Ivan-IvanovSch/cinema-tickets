using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public class CinemasService(ApplicationDbContext db, ILogger<CinemasService> logger)
    : EntityService<Cinema>(db, logger), ICinemasService
{
}
