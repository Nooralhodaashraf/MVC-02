using MVC_02.ViewModel.Memberships;
using MVC_02.Entites;

namespace MVC_02.Service.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlanForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync( CreateMemberShipViewModel createMemberShipViewModel  ,CancellationToken ct = default);

        Task<bool> CancelMembershipAsync(int MembershipId, CancellationToken ct = default);
    }
}
