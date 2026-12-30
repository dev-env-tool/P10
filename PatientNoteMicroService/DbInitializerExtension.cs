using PatientNoteMicroService.Context;
using PatientNoteMicroService.Seed;

namespace PatientNoteMicroService
{

    internal static class DbInitializerExtension
    {

        public static async Task<IApplicationBuilder> SeedDatabase(this IApplicationBuilder app)
        {
            ArgumentNullException.ThrowIfNull(app, nameof(app));

            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;
            try
            {
                var context = services.GetRequiredService<MongoDbContext>();
                await SeedData.Initialize(services);
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred seeding the DB.");
            }

            return app;
        }

    }
}
