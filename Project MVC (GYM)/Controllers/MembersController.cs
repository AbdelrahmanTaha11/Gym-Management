using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Member;
using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Project_MVC__GYM_.Controllers;

public class MembersController : Controller
{
    private readonly IMemberServices _memberServices;

    public MembersController(IMemberServices memberServices)
    {
        _memberServices = memberServices;
    }


    public async Task<IActionResult> Index()
    {
        var members = await _memberServices.GetAllMembersAsync();
        return View(members);
    }


    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberViewModel model)
    {
        if (!ModelState.IsValid)
            return View(nameof(Create), model);

        var result = await _memberServices.AddMemberAsync(model);

        if (result)
        {
            TempData["SuccessMessage"] = "Member added successfully!";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(string.Empty, "Failed to add member. The email or phone number may already be used.");
        return View(nameof(Create), model);
    }


    public async Task<IActionResult> MemberDetails(int id)
    {
        var member = await _memberServices.GetMemberDetailsByIdAsync(id);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found!";

        }

        return View(member);
    }

    public async Task<IActionResult> HealthRecordDetails(int id)
    {

        var record = await _memberServices.GetMemberHealthRecordAsync(id);
        if (record is null)
        {
            TempData["ErrorMessage"] = "No Health Record Found !";
            return RedirectToAction(nameof(Index));

        }

        return View(record);

    }

    [HttpGet]
    public async Task<IActionResult> EditMember( int id)
    {
        var member = await _memberServices.GetMemberToUpdateAsync(id);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member Not Found!";
            return RedirectToAction(nameof(Index));
        }
        return View(member);


    }

    [HttpPost]
    public async Task<IActionResult> EditMember([FromRoute] int id, MemberToUpdateViewModel model)
    {
        //Check ModelState
        if (!ModelState.IsValid) return View(model);

        var result = await _memberServices.UpdateMemberAsync(id, model);

        if (result)
            TempData["SuccessMessage"] = "Member Update Successfully";

        else
            TempData["ErrorMessage"] = "Failed To Update Member";

        return RedirectToAction(nameof(Index));

    }

    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var member = await _memberServices.GetMemberDetailsByIdAsync(id);

        if (member is null)
        {
            TempData["ErrorMessage"] = "Member Not Found";

            return RedirectToAction(nameof(Index));

        }
        return View();

    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {

        var result = await _memberServices.DeleteMemberAsync(id);

        if (result  )
          TempData["SuccessMessage"] = "Member Deleted Successfully";

        else
            TempData["ErrorMessage"] = "Failed To Delete Member";


        return RedirectToAction(nameof(Index));

    }
}
