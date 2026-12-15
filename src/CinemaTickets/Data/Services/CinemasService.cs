using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class CinemasService:ICinemasService
    {
        private readonly ApplicationDbContext _db;
        public CinemasService(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Cinema>> GetAll()
        {
            var allCinemas = await _db.Cinemas.ToListAsync();
            return allCinemas;
        }
        public async void Add(Cinema cinema)
        {
            _db.Cinemas.Add(cinema);
            await _db.SaveChangesAsync();
        }

        public async Task Delete(int Id)
        {
            var cinema = await _db.Cinemas.FirstOrDefaultAsync(n => n.Id == Id);

            if(cinema is not null)
            {
                _db.Cinemas.Remove(cinema);
                await _db.SaveChangesAsync();
            }
        }



        public async Task<Cinema> GetById(int id)
        {
            var cinema = await _db.Cinemas.FirstOrDefaultAsync(x => x.Id == id);
            return cinema;
        }

        public async Task<Cinema> Update(int Id, Cinema newCinema)
        {
            _db.Cinemas.Update(newCinema);
            _db.SaveChangesAsync();
            return newCinema;
        }
    }
}
