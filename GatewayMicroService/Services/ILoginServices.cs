using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SharedLibrary;

namespace GatewayMicroService.Services
{
    public interface ILoginService
    {
        Task<Microsoft.AspNetCore.Identity.SignInResult> Login([FromBody] LoginDto loginDto);
        Task<LoginResponseDto> GetResponseLoginDto(LoginDto loginDto);
        Task<LoginResponseDto> GetLoginResponseDtoById(string id);
        Task<bool> Logout();

    }
}