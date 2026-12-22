using MVC_02.Repositories.Interfaces;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Analytical;

namespace MVC_02.Service.Classes
{
    public class AnatycalSevice : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly IPlanRepository planRepository;
        private readonly IMembershipRepository membershipRepository;

        public AnatycalSevice(IMemberRepository memberRepository,
                                ITrainerRepository trainerRepository,
                                ISessionRepository sessionRepository,
                                IPlanRepository planRepository,
                                IMembershipRepository membershipRepository)
        {
            this.memberRepository = memberRepository;
            this.trainerRepository = trainerRepository;
            this.sessionRepository = sessionRepository;
            this.planRepository = planRepository;
            this.membershipRepository = membershipRepository;
        }
        async Task<AnalyticalViewModel> IAnalyticalService.GetAnalyticalDataAsync(CancellationToken ct)
        {
            var now = DateOnly.FromDateTime(DateTime.Now);
            var activePlans =await planRepository.GetAllAsync(P => P.IsActive, ct);
            return new AnalyticalViewModel()
            {
                TotalMembers =await memberRepository.CountAsync(null, ct),
                TotalTrainers = await trainerRepository.CountAsync(null, ct),
                ActiveMembers = await memberRepository.CountAsync(M => M.MemberSubscribtion.Any(S => S.StartDate <= now), ct),
                UpcomingSessions = await sessionRepository.CountAsync(S => S.StartDate > now, ct),
                OngoingSessions = await sessionRepository.CountAsync(S => S.StartDate <= now && S.EndDate >= now, ct),
                CompletedSessions = await sessionRepository.CountAsync(S => S.EndDate < now, ct),
                ActivePlans=  activePlans.Count()
            };


        }
    }
}
