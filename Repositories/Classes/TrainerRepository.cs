using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Classes
{
    public class TrainerRepository :IGenaricRepository<Trainer>
    {

        private readonly GymDBContext dBContext;

        public TrainerRepository(GymDBContext dBContext)
        {
            this.dBContext = dBContext;
        }


        public async Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
        {
            dBContext.Trainers.Add(entity);
            return await saveAsync(ct);
        }

        public async Task<bool> CheckPhoneEmailAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dBContext.Trainers.AnyAsync(exp, ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            dBContext.Trainers.Remove(trainer);
            return await saveAsync(ct);
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await dBContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dBContext.Trainers.FindAsync(id, ct);
        }

        public async Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dBContext.Trainers.FirstOrDefaultAsync(exp, ct);
        }

       

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await saveAsync(ct);
        }

        private async Task<int> saveAsync(CancellationToken ct)
        {
            try
            {
                return await dBContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;

            }
        }
    }
}
