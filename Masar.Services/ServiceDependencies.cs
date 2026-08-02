using GymManagmentBLL.Services.AttachmentService;
using Masar.Services_Abstraction;
using Microsoft.Extensions.DependencyInjection; 
namespace Masar.Services
{
    public static class ServiceDependencies
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ITripService, TripService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IUserServices, UserServices>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IAttachmentService, AttachmentService>();


            return services;
        }
    }
}