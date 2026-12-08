using GatewayMicroService.Dto;
using GatewayMicroService.Services;
using Microsoft.AspNetCore.Mvc;


namespace GatewayMicroService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _iLoginService;

        public LoginController(ILoginService loginService)
        {
            _iLoginService = loginService;
        }


        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginModel)
        {
            var result = await _iLoginService.Login(loginModel);
            if (result.Succeeded)
            {
                return Ok("Access denied");
            }
            return BadRequest("Access denied");
        }


        [HttpPost]
        [Route("Logout")]
        public async Task<IActionResult> Logout()
        {
            var result = _iLoginService.Logout();

            if (result.IsCompletedSuccessfully)
            {
                return Ok("Logged out");
            }
            return BadRequest("Logout failed");
        }
    }
}