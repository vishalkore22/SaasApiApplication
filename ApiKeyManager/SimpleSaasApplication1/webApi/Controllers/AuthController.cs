using DotNetCore;
using DotNetCore.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using webApi.Repository;
using webApi.Services;

namespace webApi.Controllers
{   
    public class AuthController : BaseController
    {
        private readonly IJwtServices _jwtServices;
        private readonly UserManager<IdentityUser> _userManager;

        private readonly IApplicationService _applicationService;
        public AuthController(IJwtServices jwtService, UserManager<IdentityUser> userManager, IApplicationService applicationService)
        {
            _jwtServices = jwtService;
            _userManager = userManager;
            _applicationService = applicationService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Demo user validation (Replace with DB check)
            if (model.Username == model.Username && model.Password == model.Password)
            {
                var token = _jwtServices.GenerateToken(model.Username);
                var user = await _userManager.FindByNameAsync(model.Username);
                return Ok(new
                {
                    token = token,
                    Username= user.UserName
                });
            }

            return Unauthorized();
        }

        [HttpGet("Application")]

        public async Task<IActionResult> GetApplication()
        {
            var Application= await _applicationService.GetApplications();
            if (Application != null)
            {
                return Ok(Application);
            }
            return NotFound();
        }

        [HttpPost("Create")]

        public async Task<IActionResult> CreateApplication(Application app)
        {
            var result = await _applicationService.CreateApplication(app);
            if (result !=null)
            {
                return Ok(result);
            }
            return BadRequest(new
            {
                message = "Failed to create application"
            });
        }

        [HttpPost("Delete")]

        public async Task<IActionResult> DeleteApplication(int id)
        {
            var result = await _applicationService.DeleteApplication(id);
            if (result !=null)
            {
                return Ok(result);
            }
            return NotFound(new
            {
                message = "Application not found"
            });
        }



        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);           
            
            var user = new IdentityUser
            {
                UserName = model.UserName,
                //Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                return Ok(new
                {
                    message = "User registered successfully"
                });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return BadRequest(ModelState);
        }


    }
}
