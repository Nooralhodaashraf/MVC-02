using MVC_02.Entites;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenaricRepository<Trainer>
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);

        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Trainer entity, CancellationToken ct = default);
        Task<bool> CheckPhoneEmailAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
        Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
    }
}
