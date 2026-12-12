using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace C48GYM_System_FrontRepo.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }
        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }
        #endregion

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var model = await _sessionService.GetCreateFormAsync(ct);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel newSession, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await _sessionService.PopulateTrainersAsync(newSession, ct);
                return View(newSession);
            }

            var (success, message) = await _sessionService.CreateSessionAsync(newSession, ct);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                await _sessionService.PopulateTrainersAsync(newSession, ct);
                return View(newSession);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var (session, error) = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel updatedSession, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await _sessionService.PopulateTrainersAsync(updatedSession, ct);
                return View(updatedSession);
            }

            var (success, message) = await _sessionService.UpdateSessionAsync(id, updatedSession, ct);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                await _sessionService.PopulateTrainersAsync(updatedSession, ct);
                return View(updatedSession);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var (success, message) = await _sessionService.DeleteSessionAsync(id, ct);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
