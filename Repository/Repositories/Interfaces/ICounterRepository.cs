using Domain.Entities;

namespace Repository.Repositories.Interfaces
{
    public interface ICounterRepository : IBaseRepository<Counter>
    {
        Task<Counter> GetByNameAsync(string name);
        Task<string> GenerateStockCodeAsync();
        Task<string> GenerateOrderCodeAsync();
    }
}
