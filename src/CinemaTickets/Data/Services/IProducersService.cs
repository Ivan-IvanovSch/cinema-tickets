using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IProducersService
    {

        Task<IEnumerable<Producer>> GetAll();
        Task<Producer> GetById(int id);
        void Add(Producer producer);
        Task<Producer> Update(int Id, Producer newProducer);
        Task Delete(int Id);
    }
}
