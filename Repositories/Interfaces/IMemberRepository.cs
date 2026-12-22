using MVC_02.Entites;
using System.Linq.Expressions;

namespace MVC_02.Repositories.Interfaces
{
    public interface IMemberRepository : IGenaricRepository<Member>
    {

        Task<string?> GetMemberPhoto(int memberId, CancellationToken ct =default );

    }
}
