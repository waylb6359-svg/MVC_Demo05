using MVC_Demo05.Contexts;
using MVC_Demo05.Entities;

namespace MVC_Demo05.Repositories;

public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
{
    public TrainerRepository(GymDbContext context) : base(context) { }
}

