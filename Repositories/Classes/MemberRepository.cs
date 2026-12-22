using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Classes
{
    public class MemberRepository : GenaricRepository<Member>, IMemberRepository
    {
        private readonly GymDBContext dBContext;

        public MemberRepository(GymDBContext dBContext):base(dBContext)
        {
            this.dBContext = dBContext;
        }

        public Task<string?> GetMemberPhoto(int memberId, CancellationToken ct = default)
        {

            return dBContext.Members.AsNoTracking().Where(M => M.Id == memberId).Select(M => M.photo).FirstOrDefaultAsync(ct);

        }


  
    }
}
