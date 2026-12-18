using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.plan;

namespace MVC_02.Service.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo, IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetPlanById(id, ct);
            if (plan is null || !plan.IsActive)
                return null;


            var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if (HasMemberships)
                return null;
            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price

            };
            return PlanVM;

        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {

            var plan = await planRepo.GetPlanById(id, ct);
            if (plan is null) return false;
            var HasMemberships = await membershipRepo.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now);
            if (HasMemberships) return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

           return await planRepo.UpdateAsync(ct)>0 ;











        }

        public async Task<bool> updatePlanAsync(int id, EditPlanViewModel Plan, CancellationToken ct = default)
        {

            var planDB = await planRepo.GetPlanById(id, ct);
            if (planDB is null || !planDB.IsActive)
                return false;
            var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if (HasMemberships)
                return false;


            planDB.Price = Plan.Price;
            planDB.DurationDays = Plan.DurationDays;
            planDB.Description = Plan.Description;
            planDB.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);

            if (result > 0)
                return true;
            return false;





        }

        async Task<IEnumerable<PlanViewModel>> IPlanService.GetAllPlansAsync(CancellationToken ct)
        {
            var plans = await planRepo.GetAllAsync(null);
            var planVM = plans.Select(p => new PlanViewModel()
            {

                id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive

            });
            return planVM;
        }
    }
}
