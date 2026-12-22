using Microsoft.AspNetCore.Mvc;
using MVC_Demo05.Services;
using MVC_Demo05.ViewModels.Members;

namespace MVC_Demo05.Controllers;

public class MemberController : Controller
{
    private const string PhotoFolder = "members";
    private readonly IMemberService _members;
    private readonly IAttachmentService _attachments;

    public MemberController(IMemberService members, IAttachmentService attachments)
    {
        _members = members;
        _attachments = attachments;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewData["Title"] = "Members";
        return View(await _members.GetAllAsync(ct));
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var member = await _members.GetDetailsAsync(id, ct);
        return member == null ? NotFound() : View(member);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add member";
        return View(new CreateMemberViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
    {
        ViewData["Title"] = "Add member";
        if (!ModelState.IsValid) return View(model);
        if (await _members.EmailExistsAsync(model.Email, ct: ct)) ModelState.AddModelError(nameof(model.Email), "This email is already registered.");
        if (await _members.PhoneExistsAsync(model.Phone, ct: ct)) ModelState.AddModelError(nameof(model.Phone), "This phone number is already registered.");
        if (!ModelState.IsValid) return View(model);
        string? photo = null;
        if (model.PhotoFile is { Length: > 0 } file)
        {
            await using var stream = file.OpenReadStream();
            photo = await _attachments.UploadAsync(stream, file.FileName, PhotoFolder, ct);
            if (photo == null)
            {
                ModelState.AddModelError(nameof(model.PhotoFile), "Choose a JPG or PNG image up to 5 MB.");
                return View(model);
            }
        }
        if (!await _members.CreateAsync(model, photo, ct))
        {
            if (photo != null) _attachments.Delete(photo, PhotoFolder);
            ModelState.AddModelError(string.Empty, "Email and phone must be unique.");
            return View(model);
        }
        TempData["SuccessMessage"] = "Member added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await _members.GetForEditAsync(id, ct);
        if (model == null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }
        ViewData["Title"] = "Edit member";
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, EditMemberViewModel model, CancellationToken ct)
    {
        var existing = await _members.GetForEditAsync(id, ct);
        if (existing == null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }
        ViewData["Title"] = "Edit member";
        model.Name = existing.Name;
        if (!ModelState.IsValid) return View(model);
        if (await _members.EmailExistsAsync(model.Email, id, ct)) ModelState.AddModelError(nameof(model.Email), "This email is already registered.");
        if (await _members.PhoneExistsAsync(model.Phone, id, ct)) ModelState.AddModelError(nameof(model.Phone), "This phone number is already registered.");
        if (!ModelState.IsValid) return View(model);
        if (!await _members.UpdateAsync(id, model, ct))
        {
            ModelState.AddModelError(string.Empty, "Failed to update member.");
            return View(model);
        }
        TempData["SuccessMessage"] = "Member updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var member = await _members.GetDetailsAsync(id, ct);
        if (member == null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(member);
    }

    [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var photo = await _members.GetPhotoAsync(id, ct);
        if (!await _members.DeleteAsync(id, ct))
            TempData["ErrorMessage"] = "Member not found or has a current membership.";
        else
        {
            if (photo != null) _attachments.Delete(photo, PhotoFolder);
            TempData["SuccessMessage"] = "Member deleted successfully.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Picture(int id, CancellationToken ct)
    {
        var photo = await _members.GetPhotoAsync(id, ct);
        if (photo == null) return NotFound();
        var result = _attachments.GetFile(photo, PhotoFolder);
        return result == null ? NotFound() : File(result.Value.Stream, result.Value.ContentType);
    }
}


