using Domain.Entities;

namespace Repository.Repositories.Interfaces
{
    public interface ISizeRepository : IBaseRepository<Size>
    {
        Task<bool> CheckProducts(int sizeId);
        
    }
}
