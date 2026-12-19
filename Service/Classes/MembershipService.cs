using AutoMapper;
using MVC_02.ViewModel.Memberships;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using MVC_02.Service.Interfaces;
using System.Linq.Expressions;

namespace MVC_02.Service.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository membershipRepo;
        private readonly IMapper mapper;
        private readonly IGenaricRepository<Member> memberRebo;
        private readonly IPlanRepository planRebo;

        public MembershipService(IMembershipRepository membershipRepo, IMapper mapper
                                        ,IGenaricRepository<Member> MemberRebo
                                         , IPlanRepository PlanRebo)
        {
            this.membershipRepo = membershipRepo;
            this.mapper = mapper;
            memberRebo = MemberRebo;
            planRebo = PlanRebo;
        }


        public async Task<IEnumerable<MembershipViewModel>> GetMembershipsAsync(CancellationToken ct = default)
        {
            var membirships = await membershipRepo.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);

            var membershipsVM = mapper.Map<IEnumerable<MembershipViewModel>>(membirships);
            return membershipsVM;

        }
        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(CancellationToken ct = default)
        {
            var members = await memberRebo.GetAllAsync();
            var MembersSVM= mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
            return MembersSVM;          
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlanForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await planRebo.GetAllAsync(P=>P.IsActive==true,ct);
            var PlansSVM = mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
            return PlansSVM;
        }

        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel createMemberShipViewModel, CancellationToken ct = default)
        {
            if (!await memberRebo.AnyAsync(M => M.Id == createMemberShipViewModel.MemberId, ct)) return false;
            var plan = await planRebo.GetPlanById(createMemberShipViewModel.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;
            var startDate = createMemberShipViewModel.StartDate ?? DateTime.Now;
            if (startDate < DateTime.Now.Date) return false;

            var LatestEndDate = await membershipRepo.GetLatestEndDateAsync(createMemberShipViewModel.MemberId, DateTime.Now);
            if (LatestEndDate.HasValue && startDate < LatestEndDate.Value)
                startDate = LatestEndDate.Value;
            var membership = new Membership()
            {
                MemberId = createMemberShipViewModel.MemberId,
                PlanId = createMemberShipViewModel.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)

            };
            return await membershipRepo.AddAsync(membership, ct) > 0;



        }

        public async Task<bool> CancelMembershipAsync(int MembershipId, CancellationToken ct = default)
        {
var membership = await membershipRepo.GetFirstOrDefault(M=>M.Id == MembershipId && M.EndDate > DateTime.Now, ct);
            if (membership is null) return false;
            if(membership.StartDate > DateTime.Now) { 
                return await membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await membershipRepo.UpdateAsync( ct) > 0;
            }
        }
    }
}
