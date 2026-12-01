using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Repositories.Classes;
using MVC_02.Repositories.Interfaces;

namespace MVC_02.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository PlanRepo;
        public PlansController(IPlanRepository planRepo)
        {
            this.PlanRepo = planRepo;
        }

        public IPlanRepository PlanRepo { get; }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();
            return View(plans);
        }

        public async Task<IActionResult> Edit()
        {

        }

    }
}
