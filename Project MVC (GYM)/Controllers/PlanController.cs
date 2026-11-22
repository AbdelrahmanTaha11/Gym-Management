using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace Project_MVC__GYM_.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planService.GetAllPlansAsync();
            return View(plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan = await _planService.GetPlanDetailsAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found!";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePlanViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _planService.CreatePlanAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.error ?? "Failed to create the plan.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Plan created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found!";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, PlanToUpdateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _planService.UpdatePlanAsync(id, model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.error ?? "Failed to update the plan.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Plan updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var result = await _planService.ToggleStatusAsync(id);

            if (result.Success)
                TempData["SuccessMessage"] = "Plan status changed successfully!";
            else
                TempData["ErrorMessage"] = result.error ?? "Failed to change the plan status.";

            return RedirectToAction(nameof(Index));
        }
    }
}