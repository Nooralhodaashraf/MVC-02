using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Entites;
using MVC_02.Repositories.Classes;
using MVC_02.Repositories.Interfaces;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.plan;
using System.Numerics;

namespace MVC_02.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService planService;

        public PlansController(IPlanService planService)
        {
            this.planService = planService;
        }


        #region GetAllPlans
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planVM = await planService.GetAllPlansAsync(ct);


            return View(planVM);
        }
        #endregion
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var PlanVM = await planService.GetPlanToUpdateAsync(id, ct);
            if(PlanVM is null)
            {
                TempData["ErrorMsg"] = "This plan can't be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(PlanVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid) { return View(plan); }




            var result = await planService.updatePlanAsync(id, plan, ct);
            if (result is true)
            {
                TempData["SuccessMsg"] = "Plan updated Successfully";

                return RedirectToAction(nameof(Index));
            }
            else
            {

            ModelState.AddModelError("", "Failed to Update...");
            return View(plan);

            }



        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMsg"] = "Plan Status Changed Successfully";

            }
            else
            {
                TempData["ErrorMsg"] = "Failed to Change Status";

            }
            return RedirectToAction(nameof(Index));
        }
    }
}
