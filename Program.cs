using Microsoft.EntityFrameworkCore;
using MVC_Demo05.Contexts;
using MVC_Demo05.Profiles;
using MVC_Demo05.Repositories;
using MVC_Demo05.Services;

namespace MVC_Demo05;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllersWithViews();
        builder.Services.AddDbContext<GymDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("GymDb")));
        builder.Services.AddAutoMapper(_ => { }, typeof(GymMappingProfile));
        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        builder.Services.AddScoped<IPlanRepository, PlanRepository>();
        builder.Services.AddScoped<IMemberRepository, MemberRepository>();
        builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
        builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
        builder.Services.AddScoped<IGymSessionRepository, GymSessionRepository>();
        builder.Services.AddScoped<IPlanService, PlanService>();
        builder.Services.AddScoped<IMemberService, MemberService>();
        builder.Services.AddScoped<IMembershipService, MembershipService>();
        builder.Services.AddScoped<ITrainerService, TrainerService>();
        builder.Services.AddScoped<IGymSessionService, GymSessionService>();
        builder.Services.AddScoped<IAttachmentService, AttachmentService>();
        var app = builder.Build();
        await app.MigrateAndSeedDataAsync();
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseMiddleware<Middleware.RequestTimeMiddleware>();
        app.UseAuthorization();
        app.MapStaticAssets();
        app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id:int?}").WithStaticAssets();
        app.Run();
    }
}


