using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Demo05.Repositories;
using MVC_Demo05.Services;
using MVC_Demo05.ViewModels.Sessions;

namespace MVC_Demo05.Controllers;

public class SessionController : Controller
{
    private readonly IGymSessionService _service;
    private readonly ITrainerRepository _trainers;

    public SessionController(IGymSessionService service, ITrainerRepository trainers)
    {
        _service = service;
        _trainers = trainers;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewData["Title"] = "Sessions";
        return View((await _service.GetAllAsync(ct)).OrderBy(s => s.StartDate).ToList());
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var session = await _service.GetByIdAsync(id, ct);
        return session == null ? NotFound() : View(session);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        ViewData["Title"] = "New session";
        await LoadTrainers(ct: ct);
        return View(new CreateGymSessionViewModel { StartDate = DateTime.Today.AddDays(1), EndDate = DateTime.Today.AddDays(1).AddHours(1) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateGymSessionViewModel model, CancellationToken ct)
    {
        ViewData["Title"] = "New session";
        await LoadTrainers(model.TrainerId, ct);
        await ValidateSession(model, ct);
        if (!ModelState.IsValid) return View(model);
        if (!await _service.CreateAsync(model, ct))
        {
            ModelState.AddModelError(string.Empty, "Failed to create session.");
            return View(model);
        }
        TempData["SuccessMessage"] = "Session created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var item = await _service.GetByIdAsync(id, ct);
        if (item == null || item.Status != "Upcoming") return NotFound();
        ViewData["Title"] = "Edit session";
        await LoadTrainers(item.TrainerId, ct);
        return View(new CreateGymSessionViewModel { Description = item.Description, TrainerId = item.TrainerId, StartDate = item.StartDate, EndDate = item.EndDate, Capacity = item.Capacity });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CreateGymSessionViewModel model, CancellationToken ct)
    {
        var item = await _service.GetByIdAsync(id, ct);
        if (item == null || item.Status != "Upcoming") return NotFound();
        ViewData["Title"] = "Edit session";
        await LoadTrainers(model.TrainerId, ct);
        await ValidateSession(model, ct);
        if (!ModelState.IsValid) return View(model);
        if (!await _service.UpdateAsync(id, model, ct))
        {
            ModelState.AddModelError(string.Empty, "Failed to update session.");
            return View(model);
        }
        TempData["SuccessMessage"] = "Session updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var item = await _service.GetByIdAsync(id, ct);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        if (!await _service.DeleteAsync(id, ct))
        {
            TempData["ErrorMessage"] = "Ongoing sessions cannot be deleted.";
            return RedirectToAction(nameof(Details), new { id });
        }
        TempData["SuccessMessage"] = "Session deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadTrainers(int selected = 0, CancellationToken ct = default)
        => ViewBag.Trainers = new SelectList(await _trainers.GetAllAsync(ct: ct), "Id", "Name", selected);

    private async Task ValidateSession(CreateGymSessionViewModel model, CancellationToken ct)
    {
        if (model.StartDate <= DateTime.Now) ModelState.AddModelError(nameof(model.StartDate), "Start date must be in the future.");
        if (model.EndDate <= model.StartDate) ModelState.AddModelError(nameof(model.EndDate), "End date must be after the start date.");
        if (await _trainers.FirstOrDefaultAsync(t => t.Id == model.TrainerId, ct: ct) == null) ModelState.AddModelError(nameof(model.TrainerId), "Choose an existing trainer.");
    }
}

