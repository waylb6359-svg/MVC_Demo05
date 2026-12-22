using MVC_Demo05.Configurations;
using Microsoft.EntityFrameworkCore;
using MVC_Demo05.Entities;

namespace MVC_Demo05.Contexts;

public class GymDbContext : DbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<GymSession> Sessions => Set<GymSession>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ConfigureGymEntities();
    }
}


