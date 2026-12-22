using MVC_Demo05.Entities;

namespace MVC_Demo05.Repositories;

public interface IGymSessionRepository : IGenericRepository<GymSession>
{
    Task<List<GymSession>> GetAllWithTrainerAsync(CancellationToken ct = default);
}

