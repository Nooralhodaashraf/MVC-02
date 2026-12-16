using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_02.Entites;
using MVC_02.Service.Classes;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Sessions;

namespace MVC_02.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionsService;
        private readonly IMapper mapper;
        private readonly ITrainerService trainerService;

        public SessionController(ISessionService sessionsService,IMapper mapper ,ITrainerService trainerService)
        {
            this.sessionsService = sessionsService;
            this.mapper = mapper;
            this.trainerService = trainerService;
        }



        public async Task<IActionResult> Index(CancellationToken ct = default)
        { 
          var sessions= await sessionsService.GetAllAsync(ct);
            var sessionsVM = mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            return View(sessionsVM);
        }


        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct = default)
        {

            if (!ModelState.IsValid)
            {
                await LoadTrainers();
                return View(model);
            }
            var session = mapper.Map<Session>(model);

            var result = await sessionsService.AddAsync(session, ct);
            if (result==0)
            {
                
               ModelState.AddModelError(string.Empty, "Failed to create session");
                await LoadTrainers();

                return View(model);
            }
            TempData["SuccessMsg"] = "Session Created Successfully";
            return RedirectToAction(nameof(Index));
        }


        private async Task LoadTrainers()
        {
            var trainers = await trainerService.GetAllTrainerAsync();

            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }


        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var sessionVM = await sessionsService.GetFirstOrDefault(S=>S.Id == id   , ct);
            if (sessionVM is null)
            {
                TempData["ErrorMsg"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(sessionVM);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var session = await sessionsService.GetFirstOrDefault(S=>S.Id == id   , ct);
            if (session is null)
            {
                TempData["ErrorMsg"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {

            if (!ModelState.IsValid)
                return View(updateSession);
            var result = await sessionsService.UpdateAsync(ct);
            if (result ==0)
            {
                ModelState.AddModelError(string.Empty, "Failed to update session");
                return View(updateSession);
            }

            TempData["SuccessMsg"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> DeleteConfirmed(Session session, CancellationToken ct = default)
        {
            var sessionVM = await sessionsService.GetFirstOrDefault(S => S.Id == session.Id, ct);
            var result = await sessionsService.DeleteAsync(sessionVM,ct);
            if (result==0)
            {
                TempData["SuccessMsg"] = "Session deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMsg"] = "Failed to delete session";
            return RedirectToAction(nameof(Index));
        }


    }
}
