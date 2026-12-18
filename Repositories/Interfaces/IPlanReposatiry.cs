using MVC_02.Entites;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>> ? exp,CancellationToken ct = default);
        Task<Plan?> GetPlanById(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

    }
}
