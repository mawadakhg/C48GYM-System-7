using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;
using C48GYM_System_FrontRepo.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace C48GYM_System_FrontRepo.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }
        #endregion

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            var model = await _membershipService.GetCreateFormAsync(memberId, ct);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel newMembership, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await _membershipService.PopulateDropdownsAsync(newMembership, ct);
                return View(newMembership);
            }

            var (success, message) = await _membershipService.CreateMembershipAsync(newMembership, ct);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, message);
                await _membershipService.PopulateDropdownsAsync(newMembership, ct);
                return View(newMembership);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel([FromRoute] int id, CancellationToken ct)
        {
            var (success, message) = await _membershipService.CancelMembershipAsync(id, ct);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
