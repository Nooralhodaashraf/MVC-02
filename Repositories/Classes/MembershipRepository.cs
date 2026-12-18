using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Classes
{
    public class MembershipRepository : GenaricRepository<Membership>, IMembershipRepository
    {
        private readonly GymDBContext _dBContext;

        public MembershipRepository(GymDBContext dBContext):base(dBContext)
        {
            _dBContext = dBContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? exp = null, CancellationToken ct = default)
        {
            return exp == null ?
             await   _dBContext.Memberships.Include(m => m.Member).Include(p => p.Plan).AsNoTracking().ToListAsync(ct) :
             await   _dBContext.Memberships.Include(m => m.Member).Include(p => p.Plan).Where(exp).AsNoTracking().ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int MemberId, DateTime now, CancellationToken ct = default)
        {

            return await _dBContext.Memberships.Where(M => M.Id == MemberId && M.EndDate > now).MaxAsync(M => (DateTime?)M.EndDate,ct);



        }
    }
}
