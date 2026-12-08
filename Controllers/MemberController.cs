using Microsoft.AspNetCore.Mvc;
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
        public async Task<IActionResult> Index(CancellationToken ct)
        {

            var result = await memberService.GetAllMemberAsync(ct);
            return View(result);
        }

    }
}
