using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class ActorsService : IActorsService
    {
        private readonly ApplicationDbContext _db;
        public ActorsService(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Actor>> GetAll()
        {
            var allActors = await _db.Actors.ToListAsync();
            return allActors;
        }
        public async void Add(Actor actor)
        {
            _db.Actors.Add(actor);
            await _db.SaveChangesAsync();
        }

        public async Task Delete(int Id)
        {
            var actor=await _db.Actors.FirstOrDefaultAsync(n => n.Id==Id);

            if(actor is not null)
            {
                _db.Actors.Remove(actor);
                await _db.SaveChangesAsync();
            }
        }

       

        public async Task <Actor> GetById(int id)
        {
            var actor=await _db.Actors.FirstOrDefaultAsync(x => x.Id == id);
            return actor;
        }

        public async Task<Actor> Update(int Id, Actor newActor)
        {
            _db.Actors.Update(newActor);
            _db.SaveChangesAsync();
            return newActor;
        }
    }
}
