using GymManagement.BLL.Services.Classes;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Project_MVC__GYM_.Controllers;

public class SessionsController : Controller
{
    private readonly ISessionService _sessionService;



    public SessionsController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public async Task<IActionResult> Index()
    {
       var sessions = await _sessionService.GetAllSessionsAsync();

   
        return View(sessions);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {

       await DropDownList();
        return View();

    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSessionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await DropDownList();
            return View(model);
        }

        var result = await _sessionService.CreateSessionAsync(model);

        if (result.Success)
        {
            TempData["SuccessMessage"] = "Sesstion Created Successfully";
           return RedirectToAction(nameof(Index));
        }
        TempData["ErrorMessage"] = result.error;



        await DropDownList();

        return View(model);
    }


    public async Task<IActionResult> Details(int id)
    {

        var result = await _sessionService.GetSessionByIdAsync(id);

        if (result.Success) return View(result.Value);

        else
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));

        }
        


    }



    public async Task<IActionResult> Edit(int id)
    {
        var result = await _sessionService.GetSessionToUpdate(id);
        if (result.Success)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropList(), "Id", "Name");
            return View(result.Value);
        }
        else
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropList(), "Id", "Name");
            TempData["ErrorMessage"] = "Please correct the errors in the form.";
            return View(model);
        }
        var result = await _sessionService.UpdateSessionAsync(id, model);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Session Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = result.error; 
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropList(), "Id", "Name");
            return View(model);
        }
    }


    public async Task<IActionResult> Delete(int id)
    {
        var result = await _sessionService.DeleteSessionAsync(id);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Session Deleted Successfully";
        }
        else
        {
            TempData["ErrorMessage"] = result.error;
        }
        return RedirectToAction(nameof(Index));
    }





    public async Task DropDownList()
    {

        ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropList(), "Id", "Name");
        ViewBag.Categories = new SelectList(await _sessionService.GetCategorysForDropList(), "Id", "CategoryName");


    }


    public async Task<IActionResult> Schedule(DateTime? start)
    {
        var from = (start ?? DateTime.Today).Date;
        var to = from.AddDays(7);

        var sessions = (await _sessionService.GetAllSessionsAsync())
            .Where(s => s.StartDate >= from && s.StartDate < to)
            .OrderBy(s => s.StartDate)
            .ToList();

        ViewBag.From = from;
        ViewBag.To = to.AddDays(-1);
        ViewBag.PreviousStart = from.AddDays(-7).ToString("yyyy-MM-dd");
        ViewBag.NextStart = to.ToString("yyyy-MM-dd");

        return View(sessions);
    }



}
