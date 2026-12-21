using Microsoft.AspNetCore.Identity;

namespace GatewayMicroService.Seed
{
    public class IdentitySeedData
    {
        public static async Task EnsurePopulated(WebApplication app)
        {

            using (var scope = app.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

                if(!userManager.Users.Any())
                { 
                    string userAdminEmail = "admin@user.com";
                    string userAdminPassword = "Passadmin,123";

                    if (await userManager.FindByEmailAsync(userAdminEmail) == null)
                    {
                        var userAdmin = new IdentityUser();
                        userAdmin.UserName = userAdminEmail;
                        userAdmin.Email = userAdminEmail;
                        userAdmin.PasswordHash = userAdminPassword;

                        await userManager.CreateAsync(userAdmin, userAdminPassword);
                    }
                }
            }
        }
    }
}
