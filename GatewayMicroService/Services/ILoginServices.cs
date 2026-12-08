using GatewayMicroService.Dto;
using Microsoft.AspNetCore.Mvc;

namespace GatewayMicroService.Services
{
    public interface ILoginService
    {
        Task<Microsoft.AspNetCore.Identity.SignInResult> Login([FromBody] LoginDto loginModel);
        Task<bool> Logout();
    }
}