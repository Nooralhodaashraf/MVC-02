using Microsoft.AspNetCore.Mvc;
using MVC_02.Entites;
using MVC_02.Service.Interfaces;

namespace MVC_02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }
        public async Task<IActionResult> Index
            (CancellationToken ct)
        {

            var result = await memberService.GetAllMemberAsync(ct);
            return View(result);
        }



        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
                if(result is null)
            {
                TempData["ErrorMsg"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }


            return View(result);
        }

    }
}
