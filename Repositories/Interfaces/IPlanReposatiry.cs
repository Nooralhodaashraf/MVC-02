using MVC_02.Entites;

namespace MVC_02.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetPlanById(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

    }
}
