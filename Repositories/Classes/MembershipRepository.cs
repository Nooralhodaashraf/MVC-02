using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Classes
{
    public class MembershipRepository : GenaricRepository<Membership>, IMembershipRepository
    {
        private readonly GymDBContext _dBContext;

        public MembershipRepository(GymDBContext dBContext):base(dBContext)
        {
            _dBContext = dBContext;
        }
       
    }
}
