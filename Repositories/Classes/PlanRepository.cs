using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;

namespace MVC_02.Repositories.Classes
{
    public class PlanRepository : IPlanRepository 
    {
        private readonly GymDBContext _dbContext;

        public PlanRepository(GymDBContext dBContext)
        {
            _dbContext = dBContext;

        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);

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
