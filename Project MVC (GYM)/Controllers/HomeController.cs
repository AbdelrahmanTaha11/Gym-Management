using GymManagement.BLL.ViewModels.Home;
using GymManagement.DAL.DBContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_MVC__GYM_.Models;
using System.Diagnostics;

namespace Project_MVC__GYM_.Controllers;

public class HomeController : Controller
{
    private readonly AppDBContext _db;

    public HomeController(AppDBContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;

        var model = new HomeViewModel
        {
            TotalMembers = await _db.Members.CountAsync(),

            ActiveMembers = await _db.Memberships
                .Where(m => m.EndDate > now)
                .Select(m => m.MemnerID)
                .Distinct()
                .CountAsync(),

            Trainers = await _db.Trainers.CountAsync(),

            UpcomingSessions = await _db.Sessions
                .CountAsync(s => s.StartDate > now),

            OngoingSessions = await _db.Sessions
                .CountAsync(s => s.StartDate <= now && s.EndDate >= now),

            CompletedSessions = await _db.Sessions
                .CountAsync(s => s.EndDate < now)
        };

        return View(model);
    }
}