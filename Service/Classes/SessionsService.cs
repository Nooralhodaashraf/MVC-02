using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MVC_02.Entites;
using MVC_02.Repositories.Classes;
using MVC_02.Repositories.Interfaces;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Sessions;
using MVC_02.ViewModel.Trainer;
using System.Linq.Expressions;

namespace MVC_02.Service.Classes
{
    public class SessionsService : IGenaricRepository<Session>
    {

        private readonly IGenaricRepository<Session> SessionsRepo;
        
        private readonly IMapper mapper;

        public SessionsService(IGenaricRepository<Session> SessionsRepo, IMapper mapper)
        {
            this.SessionsRepo = SessionsRepo;
            this.mapper = mapper;
        }

        public async Task<bool> AddAsync(Session entity, CancellationToken ct = default)
        {
            var result = await SessionsRepo.AddAsync(entity, ct) > 0;
            return result;
        }

        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> exp, CancellationToken ct = default)
        {
            var result =await SessionsRepo.AnyAsync(exp, ct);
            return result;


        }

        public Task<int> CountAsync(Expression<Func<Session, bool>> exp, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<int> DeleteAsync(Session member, CancellationToken ct = default)
        {return await SessionsRepo.DeleteAsync(member, ct);
        }

        public Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default)
        {
            return SessionsRepo.GetAllAsync(ct);
        }

        public async Task<Session?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var SessionDB = await SessionsRepo.GetByIdAsync(id, ct);
            if (SessionDB is null || SessionDB.StartDate.CompareTo(DateTime.Now) >= 0)
                return null;
            var SessionExist = await SessionsRepo.AnyAsync(s => s.Id == id);
            if (SessionExist)
                return null;

            var result = await SessionsRepo.UpdateAsync(ct);

            if (result > 0) return SessionDB;
            return null;
        }

        public async Task<Session?> GetFirstOrDefault(Expression<Func<Session, bool>> exp, CancellationToken ct = default)
        {
            return await SessionsRepo.GetFirstOrDefault(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SessionsRepo.UpdateAsync(ct) ;
        }

        async Task<int> IGenaricRepository<Session>.AddAsync(Session entity, CancellationToken ct)
        {
            if (await SessionsRepo.AnyAsync(s => s.Id == entity.Id))
                return 0;


            var sessionsVM = mapper.Map<Session>(entity);
            var result = await SessionsRepo.AddAsync(sessionsVM, ct);

            return result;
        }

       


    }
}
