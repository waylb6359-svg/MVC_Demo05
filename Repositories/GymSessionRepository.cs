using Microsoft.EntityFrameworkCore;
using MVC_Demo05.Contexts;
using MVC_Demo05.Entities;

namespace MVC_Demo05.Repositories;

public class GymSessionRepository : GenericRepository<GymSession>, IGymSessionRepository
{
    public GymSessionRepository(GymDbContext context) : base(context) { }

    public Task<List<GymSession>> GetAllWithTrainerAsync(CancellationToken ct = default)
        => Set.AsNoTracking().Include(s => s.Trainer).ToListAsync(ct);
}

