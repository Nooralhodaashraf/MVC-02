using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;

namespace MVC_02.Repositories.Classes
{
    public class SessionRepository:GenaricRepository<Session>, ISessionRepository    
    {

        private readonly GymDBContext dBContext;

    public SessionRepository(GymDBContext dBContext) : base(dBContext)
    {
        this.dBContext = dBContext;
    }
}
}
