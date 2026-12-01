using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_02.Context;
using MVC_02.Repositories.Classes;
using MVC_02.Repositories.Interfaces;

namespace MVC_02.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository planRepo = new PlanRepository();
        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();
            return View(plans);
        }
    }
}
