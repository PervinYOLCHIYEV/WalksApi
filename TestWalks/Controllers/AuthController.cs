using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TestWalks.Models.DTO;
using TestWalks.Repositories;

namespace TestWalks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly UserManager<IdentityUser> userManager;  //what is the UserManager???
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
        }
        //POST: /api/Auth/Register
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var identityuser = new IdentityUser
            {
                UserName = registerRequestDto.UserName,
                Email = registerRequestDto.UserName
            };
            var identityResult = await userManager.CreateAsync(identityuser, registerRequestDto.Password);
            if (identityResult.Succeeded)
            {

                // Add roles ONLY if user creation succeeded
                if (registerRequestDto.Roles != null && registerRequestDto.Roles.Any()) //Add roles to this User
                {
                    identityResult = await userManager.AddToRolesAsync(identityuser, registerRequestDto.Roles);
                    if (identityResult.Succeeded)
                    {
                        return Ok("User sucessfully registered! Please login! ");
                    }
                }
            }
            return BadRequest("Wrong Password ");
        }

        //POST: api/Auth/Login
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var user = await userManager.FindByEmailAsync(loginRequestDto.UserName);
            if (user != null)
            {
                var checkPasswordResult = await userManager.CheckPasswordAsync(user, loginRequestDto.Password);
                if (checkPasswordResult)
                {
                    //Get the roles for this user 
                    var roles = await userManager.GetRolesAsync(user);
                    if (roles != null)
                    {
                        //Create token
                        var jwtToken = tokenRepository.CreateJWTToken(user, roles.ToList());
                        var response = new LoginResponseDto
                        {
                            JwtToken = jwtToken,
                        };
                        return Ok(response);
                    }           
                }
            } 
            return NotFound("User not found");
        }




    }
}

