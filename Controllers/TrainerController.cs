using Microsoft.AspNetCore.Mvc;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Member;
using MVC_02.ViewModel.Trainer;

namespace MVC_02.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }
        public async Task<IActionResult> Index
            (CancellationToken ct)
        {

            var result = await trainerService.GetAllTrainerAsync(ct);
            return View(result);
        }



        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMsg"] = "Trainer Not Found";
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
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainerView, CancellationToken ct = default)
        {

            if (!ModelState.IsValid)
                return View(createTrainerView);
            var result = await trainerService.AddAsync(createTrainerView, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create trainer");
                return View(createTrainerView);
            }
            TempData["SuccessMsg"] = "Trainer Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMsg"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateTrainerViewModel  updateTrainer, CancellationToken ct = default)
        {

            if (!ModelState.IsValid)
                return View(updateTrainer);
            var result = await trainerService.UpdateTrainerAsync(id, updateTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update trainer");
                return View(updateTrainer);
            }

            TempData["SuccessMsg"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainerVM = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainerVM is null)
            {
                TempData["ErrorMsg"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainerVM);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await trainerService.DeleteTrainerAsync(id, ct);
            if (result)
            {
                TempData["SuccessMsg"] = "Trainer deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMsg"] = "Failed to delete trainer";
            return RedirectToAction(nameof(Index));
        }
    }
}
