using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;

namespace Project_MVC__GYM_.Controllers
{
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index()
        {
            var trainers = await _trainerService.GetAllTrainersAsync();
            return View(trainers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.CreateTrainerAsync(model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to add trainer. The email or phone number may already be used.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer added successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found!";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found!";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, TrainerToUpdateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.UpdateTrainerAsync(id, model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update trainer. The email or phone number may already be used.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found!";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _trainerService.DeleteTrainerAsync(id);

            if (result)
                TempData["SuccessMessage"] = "Trainer deleted successfully!";
            else
                TempData["ErrorMessage"] = "Failed to delete trainer. They may have upcoming sessions.";

            return RedirectToAction(nameof(Index));
        }

    }
}
