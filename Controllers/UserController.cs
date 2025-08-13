using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReceptionManagementAPI.DTO;
using ReceptionManagementAPI.Interfaces;

namespace ReceptionManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var result = await _userService.LoginAsync(request);
            if (result.Success)
                return Ok(result);
            return Unauthorized(result);
        }
    }
}
