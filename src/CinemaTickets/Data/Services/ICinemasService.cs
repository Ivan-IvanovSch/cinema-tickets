using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface ICinemasService
    {
        Task<IEnumerable<Cinema>> GetAll();
        Task<Cinema> GetById(int id);
        void Add(Cinema cinema);
        Task<Cinema> Update(int Id, Cinema newCinema);
        Task Delete(int Id);
    }
}
