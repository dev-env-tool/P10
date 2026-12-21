using GatewayMicroService.Services;
using Microsoft.AspNetCore.Identity;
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
        public async Task<LoginResponseDto> Login([FromBody] LoginDto loginDto)
        {
            var result = await _iLoginService.Login(loginDto);

            if (result.Succeeded)
            {
                LoginResponseDto responseLoginDto = await _iLoginService.GetResponseLoginDto(loginDto);
                return responseLoginDto;
            }
            else
            { 
                return null;
            }
        }


        [HttpGet]
        [Route("loginresponsedto/{id}")]
        public async Task<LoginResponseDto> GetLoginResponseDtoById(Guid id)
        {
            var user = await _iLoginService.GetLoginResponseDtoById(id.ToString());
            

            if (user != null)
            {
                return user;
            }
            else
            {
                return null;
            }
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