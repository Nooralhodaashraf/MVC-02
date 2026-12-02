using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Repositories.Classes;
using MVC_02.Repositories.Interfaces;

namespace MVC_02.Controllers
{
    public class PlansController : Controller
    {

        public IPlanRepository PlanRepo { get; }
        private readonly IMembershipRepository membershipRepo;


        public PlansController(IPlanRepository planRepo , IMembershipRepository membershipRepo)
        {
            this.PlanRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await PlanRepo.GetAllAsync();
            return View(plans);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await PlanRepo.GetPlanById(id, ct);
            if(plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
              var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate >DateTime.Now);
            if (!HasMemberships)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

    }
}
