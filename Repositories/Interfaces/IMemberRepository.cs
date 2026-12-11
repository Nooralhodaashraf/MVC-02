using MVC_02.Entites;

namespace MVC_02.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
