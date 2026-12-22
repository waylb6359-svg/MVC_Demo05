using AutoMapper;
using MVC_Demo05.Entities;
using MVC_Demo05.Repositories;
using MVC_Demo05.ViewModels.Trainers;

namespace MVC_Demo05.Services;

public interface ITrainerService
{
    Task<List<TrainerViewModel>> GetAllAsync(CancellationToken ct = default);
    Task<TrainerViewModel?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TrainerToUpdateViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<bool> CreateAsync(CreateTrainerViewModel model, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, int? exceptId = null, CancellationToken ct = default);
    Task<bool> PhoneExistsAsync(string phone, int? exceptId = null, CancellationToken ct = default);
}

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _repository;
    private readonly IGymSessionRepository _sessions;
    private readonly IMapper _mapper;

    public TrainerService(ITrainerRepository repository, IGymSessionRepository sessions, IMapper mapper)
    {
        _repository = repository;
        _sessions = sessions;
        _mapper = mapper;
    }

    public async Task<List<TrainerViewModel>> GetAllAsync(CancellationToken ct = default)
        => _mapper.Map<List<TrainerViewModel>>(await _repository.GetAllAsync(ct: ct));

    public async Task<TrainerViewModel?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _repository.FirstOrDefaultAsync(t => t.Id == id, ct: ct) is { } trainer ? _mapper.Map<TrainerViewModel>(trainer) : null;

    public async Task<TrainerToUpdateViewModel?> GetForEditAsync(int id, CancellationToken ct = default)
        => await _repository.FirstOrDefaultAsync(t => t.Id == id, ct: ct) is { } trainer ? _mapper.Map<TrainerToUpdateViewModel>(trainer) : null;

    public async Task<bool> EmailExistsAsync(string email, int? exceptId = null, CancellationToken ct = default)
        => await _repository.FirstOrDefaultAsync(t => t.Id != exceptId && t.Email.ToLower() == email.ToLower(), ct: ct) != null;

    public async Task<bool> PhoneExistsAsync(string phone, int? exceptId = null, CancellationToken ct = default)
        => await _repository.FirstOrDefaultAsync(t => t.Id != exceptId && t.Phone == phone, ct: ct) != null;

    public async Task<bool> CreateAsync(CreateTrainerViewModel model, CancellationToken ct = default)
    {
        if (await EmailExistsAsync(model.Email, ct: ct) || await PhoneExistsAsync(model.Phone, ct: ct)) return false;
        var trainer = _mapper.Map<Trainer>(model);
        trainer.HireDate = DateOnly.FromDateTime(DateTime.Today);
        return await _repository.AddAsync(trainer, ct);
    }

    public async Task<bool> UpdateAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
    {
        var trainer = await _repository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
        if (trainer == null || await EmailExistsAsync(model.Email, id, ct) || await PhoneExistsAsync(model.Phone, id, ct)) return false;
        _mapper.Map(model, trainer);
        return await _repository.UpdateAsync(trainer, ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var trainer = await _repository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
        var now = DateTime.Now;
        if (trainer == null || await _sessions.FirstOrDefaultAsync(s => s.TrainerId == id && s.EndDate > now, ct: ct) != null) return false;
        return await _repository.DeleteAsync(trainer, ct);
    }
}

