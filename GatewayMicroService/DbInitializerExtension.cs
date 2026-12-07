//using GatewayMicroService.Data;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Logging;
//using GatewayMicroService;
//using System;
//using GatewayMicroService.Seed;





//namespace GatewayMicroService
//{
//    internal static class DbInitializerExtension
//    {
//        public static async Task<IApplicationBuilder> SeedDatabase(this IApplicationBuilder app)
//        {
//            ArgumentNullException.ThrowIfNull(app, nameof(app));

//            using var scope = app.ApplicationServices.CreateScope();
//            var services = scope.ServiceProvider;
//            try
//            {
//                var identityContext = services.GetRequiredService<ApplicationDbContext>();
//                bool identityCanConnect = identityContext.Database.CanConnect();

//                if (!identityCanConnect)
//                {
//                    identityContext.Database.Migrate();
//                }

//            }
//            catch (Exception ex)
//            {
//                var logger = services.GetRequiredService<ILogger<Program>>();
//                logger.LogError(ex, "An error occurred during migration the DB.");
//            }


//            try
//            {
//                //Migration for P7Referential only
//                SeedData.SeedData.Initialize(services);
//                //Migration for p7Identity done in Program await IdentitySeedData.EnsurePopulated(app);


//            }
//            catch (Exception ex)
//            {
//                var logger = services.GetRequiredService<ILogger<Program>>();
//                logger.LogError(ex, "An error occurred seeding the DB.");
//            }



//            return app;
//        }
//    }

//}
