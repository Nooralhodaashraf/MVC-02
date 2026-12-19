using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Memberships;

namespace MVC_02.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            this.membershipService = membershipService;
        }



        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await membershipService.GetMembershipsAsync(ct);

            return View(memberships);
        }



        [HttpGet]
        public async Task<IActionResult> create(CancellationToken ct)
        {
            ViewBag.Members =  new SelectList(await membershipService.GetMemberForDropDownAsync(ct),"Id" ,"Name")   ;
            ViewBag.Plans =  new SelectList(    await membershipService.GetPlanForDropDownAsync(ct), "Id", "Name");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> create(CreateMemberShipViewModel createMemberShipViewModel, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await membershipService.CreateMembershipAsync(createMemberShipViewModel, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                    ModelState.AddModelError("", "Failed to create membership.");
            }
            return View(createMemberShipViewModel);



        }



        public async Task<IActionResult> Cancel(int id , CancellationToken ct=default)
        {
            var result = await membershipService.CancelMembershipAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership.";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
