using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Classes;
using MVC_02.Repositories.Interfaces;
using MVC_02.ViewModel.plan;
using System.Numerics;

namespace MVC_02.Controllers
{
    public class PlansController : Controller
    {

        private readonly IPlanRepository PlanRepo;
        private readonly IMembershipRepository membershipRepo;


        public PlansController(IPlanRepository planRepo , IMembershipRepository MembershipRepo)
        {
            PlanRepo = planRepo;
            this.membershipRepo = MembershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await PlanRepo.GetAllAsync();
            var planVM = plans.Select(p => new PlanViewModel()
            {
              
                id =p.Id,
                Name =p.Name,
                Description=p.Description,
                DurationDays=p.DurationDays,
                Price=p.Price,
                IsActive =p.IsActive
            
            });
            return View(planVM);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await PlanRepo.GetPlanById(id, ct);
            if(plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
             
            
            var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if (HasMemberships)
            {
                return RedirectToAction(nameof(Index));
            }
            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name =plan.Name,
                Description=plan.Description,
                DurationDays=plan.DurationDays,
                Price=plan.Price

            };
            return View(PlanVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid) { return View(plan); }

            var planDB = await PlanRepo.GetPlanById(id,ct);
            if(planDB is null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(Index));

            }
            var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if (HasMemberships)
            {
                return RedirectToAction(nameof(Index));
            }


            planDB.Price = plan.Price;
            planDB.DurationDays = plan.DurationDays;
            planDB.Description = plan.Description;
            planDB.UpdatedAt = DateTime.Now;

           var result= await PlanRepo.UpdateAsync(ct);
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));
            }


            ModelState.AddModelError("", "Failed to Update...");
            return View(plan);

        }


    }
}
