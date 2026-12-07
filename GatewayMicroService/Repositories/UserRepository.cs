//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using GatewayMicroService.Data;
//using System.Data;

//namespace GatewayMicroService.Repositories
//{
//    public class UserRepository
//    {

//        public class UserRepository : IUserRepository
//        {

//            private static ApplicationDbContext? _context;
//            private readonly UserManager<IdentityUser> _userManager;


//            public UserRepository(ApplicationDbContext context,
//               UserManager<IdentityUser> userManager)
//            {
//                _context = context;
//                _userManager = userManager;
//            }


//            public async Task<IEnumerable<IdentityUser>> GetAllUsers()
//            {
//                return await _context!.Users.ToListAsync();
//            }

//            public async Task<IEnumerable<IdentityUser>> GetUserByEmail(string email)
//            {
//                return await _context!.Users.Where(u => u.Email == email)
//                                      .ToListAsync();
//            }

//            public async Task<IdentityResult> CreateUser(IdentityUser user)
//            {

//                var result = await _userManager.CreateAsync(user, user.Password);
//                bool roleIsValid1 = user.Role.Equals("Member");
//                bool roleIsValid2 = user.Role.Equals("Admin");

//                if (user != null && result.Succeeded)
//                {

//                    if (user.Role == "" || user.Role == null)
//                    {
//                        user.Role = "Member";
//                        await _userManager.AddToRoleAsync(user, user.Role);
//                        return result;
//                    }

//                    if ((!roleIsValid1) && (!roleIsValid2))
//                    {
//                        user.Role = "Member";
//                        await _userManager.AddToRoleAsync(user, user.Role);
//                        return result;
//                    }
//                    if ((roleIsValid1) || (roleIsValid2))
//                    {
//                        var test = await _userManager.AddToRoleAsync(user, user.Role);
//                        int test2 = 1;
//                        return result;
//                    }

//                }
//                return result;
//            }
//        }
//    }
//}
