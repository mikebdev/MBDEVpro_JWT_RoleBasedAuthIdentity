using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MBDEVpro.API.Controllers
{
    [Authorize(Roles = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        /// <summary>
        /// endpoint that allows a User to access User-specific functionality. This endpoint requires the user to be authenticated and have the "User" role.
        /// api/User
        /// </summary>
        /// <param name="model"></param> // test endpoint using Postman with GET method and Authorization Bearer Token
        /// <returns></returns>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("User endpoint is working!");
        }
    }
}
