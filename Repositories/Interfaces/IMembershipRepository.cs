using MVC_02.Entites;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenaricRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? exp=null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int MemberId, DateTime now, CancellationToken ct = default);
    }
}
