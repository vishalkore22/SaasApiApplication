using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace webApi.Controllers
{
    public class UserController : BaseController
    {
        [Authorize]
        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok("This is protected API");
        }
    }
}
