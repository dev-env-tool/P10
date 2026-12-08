using GatewayMicroService.Dto;
using GatewayMicroService.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace P7CreateRestApi.Services
{
    public class LoginService : ILoginService

    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;


        public LoginService(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<Microsoft.AspNetCore.Identity.SignInResult> Login(LoginDto loginDto)
        {
            var foundUser = await _userManager.FindByEmailAsync(loginDto.Email);
            if (foundUser.Id.Any())
            {
                var result = await _signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password, true, false);

                if (result.Succeeded)
                {
                    return result;
                }
                return Microsoft.AspNetCore.Identity.SignInResult.NotAllowed;
            }
            return Microsoft.AspNetCore.Identity.SignInResult.Failed;
        }

        public async Task<bool> Logout()
        {
            var result = _signInManager.SignOutAsync();
            if (result.IsCompletedSuccessfully)
            {
                return result.IsCompletedSuccessfully;
            }
            return false;
        }
    }
}
