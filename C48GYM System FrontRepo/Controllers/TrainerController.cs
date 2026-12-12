using C48GYM_System_FrontRepo.Constants;
using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace C48GYM_System_FrontRepo.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel newTrainer, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(newTrainer);

            var (success, message) = await _trainerService.CreateTrainerAsync(newTrainer, ct);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(newTrainer);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var (trainer, error) = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel updatedTrainer, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedTrainer);

            var (success, message) = await _trainerService.UpdateTrainerAsync(id, updatedTrainer, ct);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(updatedTrainer);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.SuperAdmin)]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var (success, message) = await _trainerService.DeleteTrainerAsync(id, ct);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
