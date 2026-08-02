using GymManagmentBLL.Services.AttachmentService;
using Masar.Domain.Contract;
using Masar.Domain.Entities.Idenity;
using Masar.Persistence.Data.DbContexts;
using Masar.Persistence.Data.IdentityData;
using Masar.Persistence.IdentityData.DataSeeding;
using Masar.Persistence.Repostories;
using Masar.Services;
using Masar.Services.MappingProfile;
using Masar.Services_Abstraction;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;
using WebApplication1.ExceptionHandler;
using WebApplication1.Extensions;

namespace WebApplication1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<MasarDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IUserServices, UserServices>();
            builder.Services.AddScoped<IDriverServices, DriverServices>();
            builder.Services.AddScoped<ICacheRepository, CacheRepository>();
            builder.Services.AddScoped<ICacheServices, CacheServices>();
            builder.Services.AddAutoMapper(X => X.AddProfile<MapperUser>());
            builder.Services.AddAutoMapper(X => X.AddProfile<MapperDriver>());
            builder.Services.AddAutoMapper(X => X.AddProfile<MappingTrip>());
            builder.Services.AddAutoMapper(X => X.AddProfile<MapperReport>());
            builder.Services.AddScoped<IDataIntializer, DataIntializer>();
            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
            builder.Services.AddScoped<ILiveSharedRepository, LiveSharedRepository>();
            builder.Services.AddScoped<ICaregiverInviteServices, CaregiverInviteServices>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<ITripService, TripService>();
            builder.Services.AddScoped<ISOSService, SOSService>();
            builder.Services.AddScoped<ISOSHubService, SOSHubService>();
            builder.Services.AddScoped<IReportServices, ReportServices>();
            builder.Services.AddScoped<ICaregiverServices, CaregiverServices>();
            builder.Services.AddScoped<Masar.Services_Abstraction.IAuthenticationService, Masar.Services.AuthenticationService>();

            builder.Services.AddSignalR();
            builder.Services.AddScoped<ITripHubService, TripHubService>();


            //builder.Services.AddScoped<, AuthenticationService>();

            builder.Services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StoreIdentityDbContext>();

            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")!);
            });
            builder.Services.AddDbContext<StoreIdentityDbContext>(opt =>
            {
                opt.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });


            builder.Services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; // ده لو unauthorize 
            }).AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = builder.Configuration["JWTOptions:Issuer"],
                    ValidAudience = builder.Configuration["JWTOptions:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWTOptions:SecretKey"]!))
                };
            });
            #endregion

            var app = builder.Build();
            app.MapHub<TripHub>("/tripHub");
            #region DataSeed - Apply Migrations

            await app.MigrateDatabaseAsync();
            await app.SeedDatabaseAsync();

            #endregion

            app.UseMiddleware<GlobalExceptionHandler>();

            #region Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            #endregion

            await app.RunAsync();
        }
    }
}
