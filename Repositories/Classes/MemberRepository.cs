using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;

namespace MVC_02.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDBContext dBContext;

        public MemberRepository(GymDBContext dBContext)
        {
            this.dBContext = dBContext;
        }


        async Task<IEnumerable<Member>> IMemberRepository.GetAllAsync(CancellationToken ct)
        {
            return await dBContext.Members.AsNoTracking().ToListAsync(ct);
        }
        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {

            return await dBContext.Members.FindAsync(id, ct);
        }
    }
}
