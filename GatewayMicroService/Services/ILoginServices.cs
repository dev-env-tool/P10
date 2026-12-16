using Microsoft.AspNetCore.Mvc;
using SharedLibrary;

namespace GatewayMicroService.Services
{
    public interface ILoginService
    {
        Task<Microsoft.AspNetCore.Identity.SignInResult> Login([FromBody] LoginDto loginDto);
        Task<bool> Logout();
    }
}