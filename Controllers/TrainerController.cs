using Microsoft.AspNetCore.Mvc;
using MVC_Demo05.Services;
using MVC_Demo05.ViewModels.Trainers;

namespace MVC_Demo05.Controllers;

public class TrainerController : Controller
{
    private readonly ITrainerService _trainers;
    public TrainerController(ITrainerService trainers) => _trainers = trainers;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewData["Title"] = "Trainers";
        return View(await _trainers.GetAllAsync(ct));
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var trainer = await _trainers.GetByIdAsync(id, ct);
        return trainer == null ? NotFound() : View(trainer);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateTrainerViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        await CheckContact(model.Email, model.Phone, ct: ct);
        if (!ModelState.IsValid) return View(model);
        if (!await _trainers.CreateAsync(model, ct))
        {
            ModelState.AddModelError(string.Empty, "Failed to create trainer.");
            return View(model);
        }
        TempData["SuccessMessage"] = "Trainer added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var trainer = await _trainers.GetForEditAsync(id, ct);
        return trainer == null ? NotFound() : View(trainer);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, TrainerToUpdateViewModel model, CancellationToken ct)
    {
        var trainer = await _trainers.GetByIdAsync(id, ct);
        if (trainer == null) return NotFound();
        model.Name = trainer.Name;
        if (!ModelState.IsValid) return View(model);
        await CheckContact(model.Email, model.Phone, id, ct);
        if (!ModelState.IsValid) return View(model);
        if (!await _trainers.UpdateAsync(id, model, ct))
        {
            ModelState.AddModelError(string.Empty, "Failed to update trainer.");
            return View(model);
        }
        TempData["SuccessMessage"] = "Trainer updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var trainer = await _trainers.GetByIdAsync(id, ct);
        return trainer == null ? NotFound() : View(trainer);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        if (!await _trainers.DeleteAsync(id, ct))
        {
            TempData["ErrorMessage"] = "Trainers with upcoming or ongoing sessions cannot be deleted.";
            return RedirectToAction(nameof(Details), new { id });
        }
        TempData["SuccessMessage"] = "Trainer deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CheckContact(string email, string phone, int? id = null, CancellationToken ct = default)
    {
        if (await _trainers.EmailExistsAsync(email, id, ct)) ModelState.AddModelError("Email", "This email is already registered.");
        if (await _trainers.PhoneExistsAsync(phone, id, ct)) ModelState.AddModelError("Phone", "This phone number is already registered.");
    }
}

