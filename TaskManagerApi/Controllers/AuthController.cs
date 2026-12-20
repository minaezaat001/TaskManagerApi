using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;

        public AuthController(UserManager<ApplicationUser> userManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        } 

        // POST api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto input)
        {
            var user = new ApplicationUser
            {
                UserName = input.Email,
                Email = input.Email
            };

            var result = await _userManager.CreateAsync(user, input.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("تم إنشاء الحساب بنجاح");
        }


        // POST api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto input)
        {
            var user = await _userManager.FindByEmailAsync(input.Email);
            if (user is null)
                return Unauthorized("الإيميل أو الباسوورد غلط");

            var valid = await _userManager.CheckPasswordAsync(user, input.Password);
            if (!valid)
                return Unauthorized("الإيميل أو الباسوورد غلط");

            var token = _tokenService.CreateToken(user);
            return Ok(new { token });
        }
    }
}
