using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class ProducersService:IProducersService
    {
        private readonly ApplicationDbContext _db;
        public ProducersService(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Producer>> GetAll()
        {
            var allProducers = await _db.Producers.ToListAsync();
            return allProducers;
        }
        public void Add(Producer producer)
        {
            _db.Producers.Add(producer);
            _db.SaveChanges();
        }

        public async Task Delete(int Id)
        {
            var producer = await _db.Actors.FirstOrDefaultAsync(n => n.Id == Id);
            _db.Actors.Remove(producer);
            await _db.SaveChangesAsync();
        }



        public async Task<Producer> GetById(int id)
        {
            var producer = await _db.Producers.FirstOrDefaultAsync(x => x.Id == id);
            return producer;
        }

        public async Task<Producer> Update(int Id, Producer newProducer)
        {
            _db.Producers.Update(newProducer);
            _db.SaveChangesAsync();
            return newProducer;
        }
    }
}
