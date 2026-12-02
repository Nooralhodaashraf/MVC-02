using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDBContext _dBContext;

        public MembershipRepository(GymDBContext dBContext)
        {
            _dBContext = dBContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await _dBContext.Memberships.AnyAsync(expression, ct);
        }
    }
}
