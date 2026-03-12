using Masar.Domain.Contract;
using Masar.Persistence.Data.DbContexts;
using Masar.Persistence.IdentityData.DataSeeding;
using Masar.Persistence.Repostories;
using Masar.Services;
using Masar.Services.MappingProfile;
using Masar.Services_Abstraction;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace MVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Register DbContext and onion services so MVC controllers can use them
             builder.Services.AddDbContext<MasarDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IUserServices, UserServices>();
            builder.Services.AddScoped<IDriverServices, DriverServices>();
            builder.Services.AddScoped<ICacheRepository, CacheRepository>();
            builder.Services.AddScoped<ICacheServices, CacheServices>();
            builder.Services.AddAutoMapper(x => x.AddProfile<MapperUser>());
            builder.Services.AddAutoMapper(x => x.AddProfile<MapperDriver>());
            builder.Services.AddScoped<IDataIntializer, DataIntializer>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")!);
            });

            var app = builder.Build();

            // Apply pending migrations and seed database (optional)
            try
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<MasarDbContext>();
                var pending = await db.Database.GetPendingMigrationsAsync();
                if (pending.Any())
                    await db.Database.MigrateAsync();

                var seeder = scope.ServiceProvider.GetRequiredService<IDataIntializer>();
                await seeder.IntializeAsync();
            }
            catch
            {
                // ignore errors during migration/seeding in development pipeline here
            }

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
