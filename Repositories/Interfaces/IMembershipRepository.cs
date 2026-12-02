using MVC_02.Entites;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership,bool>> expression , CancellationToken ct =default);
    }
}
