using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MBDEVpro.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {


        /// <summary>
        /// endpoint that allows an admin to access admin-specific functionality. This endpoint requires the user to be authenticated and have the "Admin" role.
        /// api/Admin
        /// </summary>
        /// <param name="model"></param> // test endpoint using Postman with GET method and Authorization Bearer Token
        /// <returns></returns>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Admin endpoint is working!");
        }


    }
}
