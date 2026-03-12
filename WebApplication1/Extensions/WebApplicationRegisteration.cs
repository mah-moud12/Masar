using Masar.Domain.Contract;
using Masar.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace WebApplication1.Extensions
{
    public static class WebApplicationRegisteration
    {
        public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var DbContextServices = Scope.ServiceProvider.GetRequiredService<MasarDbContext>();
            var PendingMigrations = await DbContextServices.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
                await DbContextServices.Database.MigrateAsync();
            return app;
        }
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var DataIntializerServices = Scope.ServiceProvider.GetRequiredService<IDataIntializer>();
            await DataIntializerServices.IntializeAsync();
            return app;

        }
    }
}
