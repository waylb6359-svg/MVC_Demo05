using MVC_Demo05.Entities;
using MVC_Demo05.Repositories;
using MVC_Demo05.ViewModels.Sessions;

namespace MVC_Demo05.Services;

public interface IGymSessionService
{
    Task<List<GymSessionViewModel>> GetAllAsync(CancellationToken ct = default);
    Task<GymSessionViewModel?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> CreateAsync(CreateGymSessionViewModel model, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, CreateGymSessionViewModel model, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

public class GymSessionService : IGymSessionService
{
    private readonly IGymSessionRepository _sessions;
    private readonly ITrainerRepository _trainers;

    public GymSessionService(IGymSessionRepository sessions, ITrainerRepository trainers)
    {
        _sessions = sessions;
        _trainers = trainers;
    }

    public async Task<List<GymSessionViewModel>> GetAllAsync(CancellationToken ct = default)
        => (await _sessions.GetAllWithTrainerAsync(ct)).Select(Map).ToList();

    public async Task<GymSessionViewModel?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _sessions.FirstOrDefaultAsync(s => s.Id == id, ct: ct);
        if (item == null) return null;
        var trainer = item.TrainerId is int trainerId ? await _trainers.FirstOrDefaultAsync(t => t.Id == trainerId, ct: ct) : null;
        item.Trainer = trainer;
        return Map(item);
    }

    public async Task<bool> CreateAsync(CreateGymSessionViewModel model, CancellationToken ct = default)
    {
        if (!Valid(model) || await _trainers.FirstOrDefaultAsync(t => t.Id == model.TrainerId, ct: ct) == null) return false;
        return await _sessions.AddAsync(new GymSession { Description = model.Description, TrainerId = model.TrainerId, StartDate = model.StartDate, EndDate = model.EndDate, Capacity = model.Capacity }, ct);
    }

    public async Task<bool> UpdateAsync(int id, CreateGymSessionViewModel model, CancellationToken ct = default)
    {
        var item = await _sessions.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);
        if (item == null || item.Status != GymSessionStatus.Upcoming || !Valid(model)
            || await _trainers.FirstOrDefaultAsync(t => t.Id == model.TrainerId, ct: ct) == null) return false;
        item.Description = model.Description;
        item.TrainerId = model.TrainerId;
        item.StartDate = model.StartDate;
        item.EndDate = model.EndDate;
        item.Capacity = model.Capacity;
        return await _sessions.UpdateAsync(item, ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _sessions.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);
        return item != null && item.Status != GymSessionStatus.Ongoing && await _sessions.DeleteAsync(item, ct);
    }

    private static bool Valid(CreateGymSessionViewModel model) => model.StartDate > DateTime.Now && model.EndDate > model.StartDate && model.Capacity is >= 1 and <= 25;

    private static GymSessionViewModel Map(GymSession item) => new()
    {
        Id = item.Id, Description = item.Description, TrainerId = item.TrainerId ?? 0,
        TrainerName = item.Trainer?.Name ?? "Former trainer", StartDate = item.StartDate,
        EndDate = item.EndDate, Capacity = item.Capacity, Status = item.Status.ToString()
    };
}

