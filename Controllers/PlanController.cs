using Microsoft.AspNetCore.Mvc;
using MVC_Demo05.Services;
using MVC_Demo05.ViewModels.Plans;

namespace MVC_Demo05.Controllers;

public class PlanController : Controller
{
    private readonly IPlanService _plans;
    public PlanController(IPlanService plans) => _plans = plans;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewData["Title"] = "Plans";
        return View(await _plans.GetAllAsync(ct));
    }

    [HttpGet]
    public async Task<JsonResult> ActivePlans(CancellationToken ct)
        => Json((await _plans.GetActivePlansAsync(ct)).Select(p => new { p.Id, p.Name, p.Price, p.DurationDays }));

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var plan = await _plans.GetByIdAsync(id, ct);
        if (plan == null || !plan.IsActive) return NotFound();
        ViewBag.PlanId = id;
        ViewBag.MaxDays = 365;
        return View(new UpdatePlanViewModel { PlanName = plan.Name, Description = plan.Description, DurationDays = plan.DurationDays, Price = plan.Price });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdatePlanViewModel model, CancellationToken ct)
    {
        var plan = await _plans.GetByIdAsync(id, ct);
        if (plan == null || !plan.IsActive) return NotFound();
        model.PlanName = plan.Name;
        ViewBag.PlanId = id;
        ViewBag.MaxDays = 365;
        if (!ModelState.IsValid) return View(model);
        if (!await _plans.UpdateAsync(id, model, ct))
        {
            TempData["ErrorMessage"] = "This plan is locked by a current or upcoming membership.";
            return RedirectToAction(nameof(Index));
        }
        TempData["SuccessMessage"] = "Plan updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
    {
        if (!await _plans.ToggleStatusAsync(id, ct))
        {
            TempData["ErrorMessage"] = "This plan cannot be deactivated while memberships are current or upcoming.";
            return RedirectToAction(nameof(Index));
        }
        TempData["SuccessMessage"] = "Plan status updated.";
        return RedirectToAction(nameof(Index));
    }
}

