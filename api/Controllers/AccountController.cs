using System;
using System.Linq;                       
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;

using System.ComponentModel.DataAnnotations;

using api.Data;
using api.models;
using api.User.models;
using api.Dtos.Account;
using api.NewUser.Dtos.Account;
using api.Login.Dtos.Account;
using api.Token.Interfaces;
using api.Repository;

namespace api.Controllers
{    
    [Route("api/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AccountController(UserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userRepository.GetUserByUsernameAsync(loginDto.Username.ToLower());

            if (user == null)
            {
                return Unauthorized("Invalid Username!");
            }

            var passwordValid = await _userRepository.CheckPasswordAsync(user, loginDto.Password);

            if (!passwordValid)
            {
                return Unauthorized("Username not found and/or password incorrect!");
            }

            return Ok(
                new NewUserDto
                {
                    Username = user.UserName,
                    Email = user.Email,
                    Token = _tokenService.CreateToken(user)
                }
            );
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegsiterDto registerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var appUser = new AppUser
                {
                    Id = Guid.NewGuid().ToString(),
                    UserName = registerDto.Username,
                    Email = registerDto.Email
                };

                var created = await _userRepository.CreateUserAsync(appUser, registerDto.Password);

                if (created)
                {
                    return Ok(
                        new NewUserDto
                        {
                            Username = appUser.UserName,
                            Email = appUser.Email,
                            Token = _tokenService.CreateToken(appUser)
                        }
                    );
                }
                else
                {
                    return StatusCode(500, "Failed to create user");
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, e);
            }
        }
    }
}