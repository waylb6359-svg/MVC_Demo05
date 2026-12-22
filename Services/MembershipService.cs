using AutoMapper;
using MVC_Demo05.Entities;
using MVC_Demo05.Repositories;
using MVC_Demo05.ViewModels.Memberships;

namespace MVC_Demo05.Services;

public interface IMembershipService
{
    Task<List<MembershipViewModel>> GetAllAsync(CancellationToken ct = default);
    Task<List<Member>> AvailableMembersAsync(CancellationToken ct = default);
    Task<List<Plan>> ActivePlansAsync(CancellationToken ct = default);
    Task<string?> CreateAsync(CreateMembershipViewModel model, CancellationToken ct = default);
    Task<bool> CancelAsync(int id, CancellationToken ct = default);
}

public class MembershipService : IMembershipService
{
    private readonly IMembershipRepository _memberships;
    private readonly IMemberRepository _members;
    private readonly IPlanRepository _plans;
    private readonly IMapper _mapper;

    public MembershipService(IMembershipRepository memberships, IMemberRepository members, IPlanRepository plans, IMapper mapper)
    {
        _memberships = memberships;
        _members = members;
        _plans = plans;
        _mapper = mapper;
    }

    public async Task<List<MembershipViewModel>> GetAllAsync(CancellationToken ct = default)
        => _mapper.Map<List<MembershipViewModel>>(await _memberships.GetAllWithDetailsAsync(ct: ct));

    public async Task<List<Member>> AvailableMembersAsync(CancellationToken ct = default)
    {
        var members = await _members.GetAllAsync(ct: ct);
        var now = DateTime.Now;
        var current = await _memberships.GetAllAsync(m => m.CancelledAt == null && m.StartDate.AddDays(m.DurationDays) > now, ct);
        var ids = current.Select(m => m.MemberId).ToHashSet();
        return members.Where(m => !ids.Contains(m.Id)).ToList();
    }

    public Task<List<Plan>> ActivePlansAsync(CancellationToken ct = default)
        => _plans.GetAllAsync(p => p.IsActive, ct);

    public async Task<string?> CreateAsync(CreateMembershipViewModel model, CancellationToken ct = default)
    {
        var plan = await _plans.FirstOrDefaultAsync(p => p.Id == model.PlanId, ct: ct);
        if (await _members.FirstOrDefaultAsync(m => m.Id == model.MemberId, ct: ct) == null) return "Choose an existing member.";
        if (plan == null || !plan.IsActive) return "Choose an active plan.";
        if (await _memberships.GetCurrentForMemberAsync(model.MemberId, ct) != null) return "This member already has an active or upcoming membership.";
        if (model.StartDate < DateOnly.FromDateTime(DateTime.Today)) return "Start date must be today or later.";
        await _memberships.AddAsync(new Membership { MemberId = model.MemberId, PlanId = plan.Id, StartDate = model.StartDate.ToDateTime(TimeOnly.MinValue), DurationDays = plan.DurationDays }, ct);
        return null;
    }

    public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
    {
        var membership = await _memberships.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
        if (membership == null || membership.Status == "Expired") return false;
        membership.CancelledAt = DateTime.Now;
        return await _memberships.UpdateAsync(membership, ct);
    }
}

