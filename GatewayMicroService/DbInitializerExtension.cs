using Microsoft.EntityFrameworkCore;
using GatewayMicroService.Data;


namespace GatewayMicroService
{

    internal static class DbInitializerExtension
    {

        public static IApplicationBuilder MigrateDatabase(this IApplicationBuilder app)
        {
            ArgumentNullException.ThrowIfNull(app, nameof(app));

            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;
            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                context.Database.Migrate();
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred migrating the DB.");
            }

            return app;
        }

    }
}
