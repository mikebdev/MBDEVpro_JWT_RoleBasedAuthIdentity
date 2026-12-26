using MBDEVpro.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NuGet.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
//using NuGet.Common;

namespace MBDEVpro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        //private readonly SignInManager<IdentityUser> _signInManager;


        public AccountController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            //_signInManager = signInManager;
        }


        /// <summary>
        /// User registration endpoint that creates a new user in the system.
        /// api/Account/Register
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Register model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = new IdentityUser { UserName = model.Username, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return BadRequest(ModelState);
            }

            // Assign role to the user
            //if (!string.IsNullOrEmpty(model.Role))
            //{
            //    if (!await _roleManager.RoleExistsAsync(model.Role))
            //    {
            //        await _roleManager.CreateAsync(new IdentityRole(model.Role));
            //    }
            //    await _userManager.AddToRoleAsync(user, model.Role);
            //}
            return Ok(new { Message = "User registered successfully!" });
        }

        /// <summary>
        /// User login endpoint that authenticates the user and generates a JWT token upon successful authentication.
        /// api/Account/login
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Token</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByNameAsync(model.Username);
            
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                return Unauthorized(new { Message = "Invalid username or password." });
            }

            if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
            {
                var userRoles = await _userManager.GetRolesAsync(user);

                var authClaims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.UserName!),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                    //new Claim(ClaimTypes.Name, user.UserName),
                    //new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };

                authClaims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    expires: DateTime.Now.AddMinutes(double.Parse(_configuration["Jwt:ExpiryMinutes"]!)),
                    claims: authClaims,
                    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)),
                    SecurityAlgorithms.HmacSha256
                    )
                );

                return Ok(new { Token = new JwtSecurityTokenHandler().WriteToken(token) });

                //foreach (var role in userRoles)
                //{
                //    authClaims.Add(new Claim(ClaimTypes.Role, role));
                //}
            }
            else
            {
                return Unauthorized(new { Message = "Invalid username or password." });
            }

            //return Ok(new(Token = new JwtSecurityTokenHandler().WriteToken(token)));
            //return Ok(new { Token = new JwtSecurityTokenHandler().WriteToken(token) });

            //// Generate JWT token
            //var token = JwtTokenGenerator.GenerateJwtToken(user, _configuration);
            //return Ok(new { Token = token });
        }


        /// <summary>
        /// endpoint that allows an admin to assign a role to a user. This endpoint requires the user to be authenticated and have the "Admin" role.
        /// api/Account/add-role
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        [HttpPost("add-role")]
        public async Task<IActionResult> AddRole([FromBody] string role)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            } 

            if(!await _roleManager.RoleExistsAsync(role))
            {
                var result = await _roleManager.CreateAsync(new IdentityRole(role));

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return BadRequest(ModelState);
                }
            }
            else
            {
                return BadRequest(new { Message = $"Role '{role}' already exists!" });
            }
            return Ok(new { Message = $"Role '{role}' created successfully!" });
        }


        /// <summary>
        /// endpoint that allows an admin to assign a role to a user. This endpoint requires the user to be authenticated and have the "Admin" role.
        /// api/Account/assign-role
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] UserRole model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByNameAsync(model.Username);

            if (user == null)
            {
                return NotFound(new { Message = $"User '{model.Username}' not found!" });
            }

            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                return NotFound(new { Message = $"Role '{model.Role}' not found!" });
            }

            var result = await _userManager.AddToRoleAsync(user, model.Role);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return BadRequest(ModelState);
            }
            return Ok(new { Message = $"Role '{model.Role}' assigned to user '{model.Username}' successfully!" });
        }



    }
}
