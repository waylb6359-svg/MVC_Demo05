using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MVC_Demo05.Contexts;
using MVC_Demo05.Entities;

namespace MVC_Demo05.Repositories;

public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
{
    public MembershipRepository(GymDbContext context) : base(context) { }

    public Task<Membership?> GetCurrentForMemberAsync(int memberId, CancellationToken ct = default)
    {
        var now = DateTime.Now;
        return FirstOrDefaultAsync(m => m.MemberId == memberId && m.CancelledAt == null && m.StartDate.AddDays(m.DurationDays) > now, ct: ct);
    }

    public async Task<bool> HasCurrentForPlanAsync(int planId, CancellationToken ct = default)
    {
        var now = DateTime.Now;
        return await FirstOrDefaultAsync(m => m.PlanId == planId && m.CancelledAt == null && m.StartDate.AddDays(m.DurationDays) > now, ct: ct) != null;
    }

    public Task<List<Membership>> GetAllWithDetailsAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
    {
        var query = Set.AsNoTracking().Include(m => m.Member).Include(m => m.Plan).AsQueryable();
        if (predicate != null) query = query.Where(predicate);
        return query.ToListAsync(ct);
    }
}

