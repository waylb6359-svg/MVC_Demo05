using MVC_Demo05.Contexts;
using MVC_Demo05.Entities;

namespace MVC_Demo05.Repositories;

public class MemberRepository : GenericRepository<Member>, IMemberRepository
{
    public MemberRepository(GymDbContext context) : base(context) { }
}
