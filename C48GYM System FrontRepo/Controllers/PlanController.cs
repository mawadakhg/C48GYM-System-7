using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;
using C48GYM_System_FrontRepo.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace C48GYM_System_FrontRepo.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans);
        }
        #endregion

        #region Edit
        [HttpGet]
        [Authorize(Roles = AppRoles.SuperAdmin)]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var (plan, error) = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.SuperAdmin)]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedPlan);

            var (success, message) = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region ToggleStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.SuperAdmin)]
        public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken ct)
        {
            var (success, message) = await _planService.ToggleStatusAsync(id, ct);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
