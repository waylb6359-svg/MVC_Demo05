using AutoMapper;
using MVC_Demo05.Entities;
using MVC_Demo05.Repositories;
using MVC_Demo05.ViewModels.Plans;

namespace MVC_Demo05.Services;

public interface IPlanService
{
    Task<List<PlanViewModel>> GetAllAsync(CancellationToken ct = default);
    Task<List<Plan>> GetActivePlansAsync(CancellationToken ct = default);
    Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
    Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default);
}

public class PlanService : IPlanService
{
    private readonly IPlanRepository _repository;
    private readonly IMembershipRepository _memberships;
    private readonly IMapper _mapper;

    public PlanService(IPlanRepository repository, IMembershipRepository memberships, IMapper mapper)
    {
        _repository = repository;
        _memberships = memberships;
        _mapper = mapper;
    }

    public async Task<List<PlanViewModel>> GetAllAsync(CancellationToken ct = default)
    {
        var plans = await _repository.GetAllAsync(ct: ct);
        var models = _mapper.Map<List<PlanViewModel>>(plans);
        foreach (var plan in models) plan.IsLocked = await _memberships.HasCurrentForPlanAsync(plan.Id, ct);
        return models;
    }

    public Task<List<Plan>> GetActivePlansAsync(CancellationToken ct = default)
        => _repository.GetAllAsync(p => p.IsActive, ct);

    public Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        => _repository.FirstOrDefaultAsync(p => p.Id == id, ct: ct);

    public async Task<bool> UpdateAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
    {
        var plan = await _repository.FirstOrDefaultAsync(p => p.Id == id, tracking: true, ct: ct);
        if (plan == null || !plan.IsActive || await _memberships.HasCurrentForPlanAsync(id, ct)) return false;
        plan.Description = model.Description;
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;
        return await _repository.UpdateAsync(plan, ct);
    }

    public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
    {
        var plan = await _repository.FirstOrDefaultAsync(p => p.Id == id, tracking: true, ct: ct);
        if (plan == null || (plan.IsActive && await _memberships.HasCurrentForPlanAsync(id, ct))) return false;
        plan.IsActive = !plan.IsActive;
        return await _repository.UpdateAsync(plan, ct);
    }
}

