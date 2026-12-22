using AutoMapper;
using MVC_Demo05.Entities;
using MVC_Demo05.Repositories;
using MVC_Demo05.ViewModels.Members;

namespace MVC_Demo05.Services;

public interface IMemberService
{
    Task<List<MemberViewModel>> GetAllAsync(CancellationToken ct = default);
    Task<MemberDetailsViewModel?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<EditMemberViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, int? exceptId = null, CancellationToken ct = default);
    Task<bool> PhoneExistsAsync(string phone, int? exceptId = null, CancellationToken ct = default);
    Task<bool> CreateAsync(CreateMemberViewModel model, string? photo, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, EditMemberViewModel model, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<string?> GetPhotoAsync(int id, CancellationToken ct = default);
}

public class MemberService : IMemberService
{
    private readonly IMapper _mapper;
    private readonly IMemberRepository _members;
    private readonly IMembershipRepository _memberships;
    private readonly IPlanRepository _plans;

    public MemberService(IMemberRepository members, IMembershipRepository memberships, IPlanRepository plans, IMapper mapper)
    {
        _mapper = mapper;
        _members = members;
        _memberships = memberships;
        _plans = plans;
    }

    public async Task<List<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
        => _mapper.Map<List<MemberViewModel>>(await _members.GetAllAsync(ct: ct));

    public async Task<MemberDetailsViewModel?> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var member = await _members.FirstOrDefaultAsync(m => m.Id == id, ct: ct);
        if (member == null) return null;
        var model = _mapper.Map<MemberDetailsViewModel>(member);
        var membership = await _memberships.GetCurrentForMemberAsync(id, ct);
        if (membership != null)
        {
            model.PlanName = (await _plans.FirstOrDefaultAsync(p => p.Id == membership.PlanId, ct: ct))?.Name;
            model.MembershipStatus = membership.Status;
            model.MembershipStartDate = membership.StartDate.ToString("dd MMM yyyy");
            model.MembershipEndDate = membership.EndDate.ToString("dd MMM yyyy");
        }
        return model;
    }

    public async Task<EditMemberViewModel?> GetForEditAsync(int id, CancellationToken ct = default)
    {
        var member = await _members.FirstOrDefaultAsync(m => m.Id == id, ct: ct);
        return member == null ? null : _mapper.Map<EditMemberViewModel>(member);
    }

    public async Task<bool> EmailExistsAsync(string email, int? exceptId = null, CancellationToken ct = default)
        => await _members.FirstOrDefaultAsync(m => m.Id != exceptId && m.Email.ToLower() == email.ToLower(), ct: ct) != null;

    public async Task<bool> PhoneExistsAsync(string phone, int? exceptId = null, CancellationToken ct = default)
        => await _members.FirstOrDefaultAsync(m => m.Id != exceptId && m.Phone == phone, ct: ct) != null;

    public async Task<bool> CreateAsync(CreateMemberViewModel model, string? photo, CancellationToken ct = default)
    {
        if (await EmailExistsAsync(model.Email, ct: ct) || await PhoneExistsAsync(model.Phone, ct: ct)) return false;
        var member = _mapper.Map<Member>(model);
        member.Photo = photo;
        return await _members.AddAsync(member, ct);
    }

    public async Task<bool> UpdateAsync(int id, EditMemberViewModel model, CancellationToken ct = default)
    {
        var member = await _members.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
        if (member == null || await EmailExistsAsync(model.Email, id, ct) || await PhoneExistsAsync(model.Phone, id, ct)) return false;
        _mapper.Map(model, member);
        return await _members.UpdateAsync(member, ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var member = await _members.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
        if (member == null || await _memberships.GetCurrentForMemberAsync(id, ct) != null) return false;
        return await _members.DeleteAsync(member, ct);
    }

    public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
        => (await _members.FirstOrDefaultAsync(m => m.Id == id, ct: ct))?.Photo;
}

