using Microsoft.EntityFrameworkCore;
using MVC_Demo05.Entities;

namespace MVC_Demo05.Configurations;

public static class GymEntityConfigurations
{
    public static void ConfigureGymEntities(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Plan>().Property(p => p.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Member>().Ignore(m => m.Address);
        modelBuilder.Entity<Trainer>().Ignore(t => t.Address);
        modelBuilder.Entity<Membership>().Ignore(m => m.EndDate).Ignore(m => m.IsUpcoming).Ignore(m => m.IsCurrent).Ignore(m => m.Status).Ignore(m => m.RemainingDays);
        modelBuilder.Entity<GymSession>().Ignore(s => s.Status);
        modelBuilder.Entity<Membership>().HasOne(m => m.Member).WithMany().HasForeignKey(m => m.MemberId);
        modelBuilder.Entity<Membership>().HasOne(m => m.Plan).WithMany().HasForeignKey(m => m.PlanId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<GymSession>().HasOne(s => s.Trainer).WithMany().HasForeignKey(s => s.TrainerId).OnDelete(DeleteBehavior.SetNull);
    }
}
