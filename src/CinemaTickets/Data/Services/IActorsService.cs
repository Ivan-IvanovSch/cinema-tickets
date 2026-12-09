using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IActorsService
    {
        Task<IEnumerable<Actor>> GetAll();
        Task<Actor> GetById(int id);
        void Add(Actor actor);
        Task<Actor> Update(int Id,Actor newActor);
        Task Delete(int Id);
    }
}
