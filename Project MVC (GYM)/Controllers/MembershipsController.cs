using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.MemberShipViewModel;
using GymManagement.BLL.ViewModels.MemberShipViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Project_MVC__GYM_.Controllers
{
    public class MembershipsController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index()
        {
            var memberships = await _membershipService.GetActiveMembershipsAsync();
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await FillDropDownsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillDropDownsAsync();
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.error ?? "Failed to create the membership.");
                await FillDropDownsAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = "Membership created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _membershipService.CancelMembershipAsync(id);

            if (result.Success)
                TempData["SuccessMessage"] = "Membership cancelled successfully!";
            else
                TempData["ErrorMessage"] = result.error ?? "Failed to cancel the membership.";

            return RedirectToAction(nameof(Index));
        }

        private async Task FillDropDownsAsync()
        {
            var members = await _membershipService.GetMembersForDropDownAsync();
            var plans = await _membershipService.GetPlansForDropDownAsync();

            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.Plans = new SelectList(plans, "Id", "Name");
        }
    }
}