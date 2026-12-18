using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Classes
{
    public class PlanRepository : IPlanRepository 
    {
        private readonly GymDBContext _dbContext;

        public PlanRepository(GymDBContext dBContext)
        {
            _dbContext = dBContext;

        }
        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>? exp  ,CancellationToken ct = default)
        {
            return exp is null?
                   await _dbContext.Plans.AsNoTracking().ToListAsync(ct)
                   : await _dbContext.Plans.AsNoTracking().Where(exp).ToListAsync(ct);

        }

        public async Task<Plan?> GetPlanById(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id],ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }


        }
    }
}
