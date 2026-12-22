using MVC_Demo05.Contexts;
using MVC_Demo05.Entities;

namespace MVC_Demo05.Repositories;

public class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    public PlanRepository(GymDbContext context) : base(context) { }
}

