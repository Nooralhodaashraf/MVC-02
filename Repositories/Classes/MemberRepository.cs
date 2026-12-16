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


        // public async Task<IEnumerable<Member>> IMemberRepository.GetAllAsync(CancellationToken ct)
        //{
        //    return await dBContext.Members.AsNoTracking().ToListAsync(ct);
        //}
        //public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        //{

        //    return await dBContext.Members.FindAsync(id, ct);
        //}

        //public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        //{
        //    dBContext.Members.Add(entity);
        //    return await saveAsync(ct);
        //}

        //private async Task<int> saveAsync(CancellationToken ct)
        //{
        //    try
        //    {
        //        return await dBContext.SaveChangesAsync(ct);
        //    }
        //    catch(Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //        return 0;

        //    }
        //}

        //public async Task<bool> CheckPhoneEmailAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        //{
        //    return await dBContext.Members.AnyAsync(exp, ct);

        //}

        //public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        //{
        //    return await dBContext.Members.FirstOrDefaultAsync(exp, ct);

        //}

        //public async Task<int> UpdateAsync(CancellationToken ct = default)
        //{

        //    return await saveAsync(ct);

        //}

        //public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        //{
        //    dBContext.Members.Remove(member);
        //    return await saveAsync(ct);

        //}
    }
}
