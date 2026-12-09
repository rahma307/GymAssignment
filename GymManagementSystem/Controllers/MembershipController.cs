using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            var vm = await _membershipService.GetCreateViewModelAsync(memberId, ct);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                var reload = await _membershipService.GetCreateViewModelAsync(model.MemberId, ct);
                model.Members = reload.Members;
                model.Plans = reload.Plans;
                return View(model);
            }

            var (success, error) = await _membershipService.CreateMembershipAsync(model, ct);
            if (!success)
            {
                ModelState.AddModelError("", error ?? "Cannot create membership.");
                var reload = await _membershipService.GetCreateViewModelAsync(model.MemberId, ct);
                model.Members = reload.Members;
                model.Plans = reload.Plans;
                return View(model);
            }

            TempData["SuccessMessage"] = "Membership Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var membership = await _membershipService.GetMembershipDetailsAsync(id, ct);
            if (membership is null)
            {
                TempData["ErrorMessage"] = "Membership Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(membership);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);
            if (!result)
                TempData["ErrorMessage"] = "Failed to Cancel Membership";
            else
                TempData["SuccessMessage"] = "Membership Cancelled Successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}
