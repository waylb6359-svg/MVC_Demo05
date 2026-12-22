using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Demo05.Services;
using MVC_Demo05.ViewModels.Memberships;

namespace MVC_Demo05.Controllers;

public class MembershipController : Controller
{
    private readonly IMembershipService _memberships;
    public MembershipController(IMembershipService memberships) => _memberships = memberships;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewData["Title"] = "Memberships";
        return View(await _memberships.GetAllAsync(ct));
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
    {
        await LoadLists(memberId ?? 0, ct: ct);
        return View(new CreateMembershipViewModel { MemberId = memberId ?? 0 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
    {
        if (ModelState.IsValid && await _memberships.CreateAsync(model, ct) is { } error) ModelState.AddModelError(string.Empty, error);
        if (!ModelState.IsValid)
        {
            await LoadLists(model.MemberId, model.PlanId, ct);
            return View(model);
        }
        TempData["SuccessMessage"] = "Membership created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int membershipId, CancellationToken ct)
    {
        if (!await _memberships.CancelAsync(membershipId, ct)) TempData["ErrorMessage"] = "This membership has already ended.";
        else TempData["SuccessMessage"] = "Membership cancelled successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLists(int memberId = 0, int planId = 0, CancellationToken ct = default)
    {
        ViewBag.Members = new SelectList(await _memberships.AvailableMembersAsync(ct), "Id", "Name", memberId);
        ViewBag.Plans = new SelectList(await _memberships.ActivePlansAsync(ct), "Id", "Name", planId);
    }
}

