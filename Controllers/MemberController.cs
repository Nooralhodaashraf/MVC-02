using Microsoft.AspNetCore.Mvc;
using MVC_02.Entites;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Member;

namespace MVC_02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService memberService,
                               IAttachmentService attachmentService )
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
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
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMemberView , CancellationToken ct=default)
        {

            if(!ModelState.IsValid)
                return View(createMemberView);
            var result =await memberService.AddAsync(createMemberView, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member");
                return View(createMemberView);
            }
            TempData["SuccessMsg"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct=default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMsg"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id ,UpdateMemberViewModel updateMember,CancellationToken ct=default) 
        {

            if(!ModelState.IsValid)
                return View(updateMember);
         var result=  await memberService.UpdateMemberAsync(id,updateMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member");
                return View(updateMember);
            }

            TempData["SuccessMsg"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct=default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id, ct);
            if(memberVM is null)
            {
                TempData["ErrorMsg"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberVM);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken ct=default)
        {
            var result = await memberService.DeleteMemberAsync(id,ct);
            if(result)
            {
            TempData["SuccessMsg"] = "Member deleted successfully";
                return RedirectToAction(nameof(Index));
            }
                TempData["ErrorMsg"] = "Failed to delete member";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberPhoto(int id, CancellationToken ct = default)
        {
            var photoPath = await memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photoPath))
            {
                return NotFound();
            }
            var fileBytes = attachmentService.GetFile(photoPath, "MembersPhoto");
            if (fileBytes is null)
            {
                return NotFound();
            }
            return File(fileBytes.Value.stream, "image/jpeg");
        }



    }
}
