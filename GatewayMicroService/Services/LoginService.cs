using GatewayMicroService.Services;
using Microsoft.AspNetCore.Identity;
using SharedLibrary;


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

        public async Task<LoginResponseDto> GetResponseLoginDto(LoginDto loginDto)
        {

            if(loginDto != null)
            {
                LoginResponseDto responseLoginDto = new();
                var foundUser = await _userManager.FindByEmailAsync(loginDto.Email);
                responseLoginDto.Id = foundUser.Id;
                responseLoginDto.Email = foundUser.Email;
                responseLoginDto.UserName = foundUser.UserName;
                responseLoginDto.SecurityStamp = foundUser.SecurityStamp;

                return responseLoginDto;
            }
            return null;       
        }

        public async Task<LoginResponseDto> GetLoginResponseDtoById(string id)
        {

            if (id != null)
            {
                IdentityUser identityUser = await _userManager.FindByIdAsync(id);
                if (identityUser != null)
                {
                    LoginResponseDto loginResponseDto = new();
                    loginResponseDto.Id = identityUser.Id;
                    loginResponseDto.Email = identityUser.Email;
                    loginResponseDto.SecurityStamp = identityUser.SecurityStamp;
                    loginResponseDto.UserName = identityUser.UserName;
                    return loginResponseDto;
                }
            }
            return null;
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
