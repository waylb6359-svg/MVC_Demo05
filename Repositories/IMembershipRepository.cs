using System.Linq.Expressions;
using MVC_Demo05.Entities;

namespace MVC_Demo05.Repositories;

public interface IMembershipRepository : IGenericRepository<Membership>
{
    Task<Membership?> GetCurrentForMemberAsync(int memberId, CancellationToken ct = default);
    Task<bool> HasCurrentForPlanAsync(int planId, CancellationToken ct = default);
    Task<List<Membership>> GetAllWithDetailsAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);
}

