using Masar.Domain.Contract;
using Masar.Domain.Entities.Idenity;
using Masar.Persistence.Data.DbContexts;
using Masar.Persistence.Data.IdentityData;
using Masar.Persistence.IdentityData.DataSeeding;
using Masar.Persistence.Repostories;
using Masar.Services;
using Masar.Services.MappingProfile;
using Masar.Services_Abstraction;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace MVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddApplicationServices();

            builder.Services.AddDbContext<StoreIdentityDbContext>(opt =>
            {
                opt.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>() 
                    .AddEntityFrameworkStores<StoreIdentityDbContext>()
                    .AddDefaultTokenProviders();

            #region DB
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
            builder.Services.AddScoped<ILiveSharedRepository, LiveSharedRepository>();
            #endregion

            builder.Services.AddAutoMapper(config =>
            {
                config.AddMaps(typeof(AssemblyReference).Assembly);
            });
            //Register DbContext and onion services so MVC controllers can use them
            builder.Services.AddDbContext<MasarDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddSignalR();

            builder.Services.AddScoped<ITripHubService, TripHubService>();

            #region Redis
            //builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            //{
            //    return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")!);
            //}); 
            #endregion 

            var app = builder.Build();
            app.MapHub<TripHub>("/tripHub");


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            await app.RunAsync();
        }
    }
}
