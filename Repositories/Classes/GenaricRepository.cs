using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Classes
{
    public class GenaricRepository<TEntity> : IGenaricRepository<TEntity> where  TEntity:BaseEntity
    {
        private readonly GymDBContext dBContext;

        public GenaricRepository(GymDBContext dBContext)
        {
            this.dBContext = dBContext;
        }



        public Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            dBContext.Set<TEntity>().Add(entity);
            return saveAsync(ct);        
        }

        public async Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {

            return await dBContext.Set<TEntity>().AnyAsync(exp, ct);
        }


        public async Task<int> DeleteAsync(TEntity member, CancellationToken ct = default)
        {
            dBContext.Set<TEntity>().Remove(member);
            return await saveAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dBContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dBContext.Set<TEntity>().FindAsync(id, ct);
        }

        public async Task<TEntity?> GetFirstOrDefault(System.Linq.Expressions.Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await dBContext.Set<TEntity>().FirstOrDefaultAsync(exp, ct);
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
        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ? await dBContext.Set<TEntity>().CountAsync(ct) : await dBContext.Set<TEntity>().CountAsync(exp, ct);

        }


    }
}
