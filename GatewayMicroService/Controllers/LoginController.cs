using GatewayMicroService.Services;
using Microsoft.AspNetCore.Mvc;
using SharedLibrary;


namespace GatewayMicroService.Controllers
{
    [ApiController]
    [Route("gateway/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _iLoginService;

        public LoginController(ILoginService loginService)
        {
            _iLoginService = loginService;
        }


        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginModel)
        {
            var result = await _iLoginService.Login(loginModel);
            if (result.Succeeded)
            {
                return Ok("Connected");
            }
            return BadRequest("Access denied");
        }


        [HttpPost]
        [Route("logout")]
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