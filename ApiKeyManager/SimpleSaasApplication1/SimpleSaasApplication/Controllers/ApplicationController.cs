using DotNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Validations;
using Newtonsoft.Json;
using SimpleSaasApplication.Interfaces;
using SimpleSaasApplication.Services;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SimpleSaasApplication.Controllers
{
    public class ApplicationController : Controller
    {
        private static List<Application> applications = new List<Application>();
        private readonly IApplicationService _applicationService;
        private readonly HttpClient _client;        
        //private readonly IApiKeyRepository _apiKeyRepository;

        public ApplicationController(HttpClient client, IApplicationService applicationService)
        {
            _client = client;
            _applicationService = applicationService;
        }

        [HttpGet]
        // View applications
        public async Task<IActionResult> Index()
        {
            List<Application> apps = new List<Application>();

            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true;


            using (HttpClient client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri("https://localhost:44371/");                

                var response = await client.GetAsync("https://localhost:44371/api/Auth/Application");

                if (response.IsSuccessStatusCode)
                {
                    //var data = await response.Content.ReadAsStringAsync();

                    apps = await response.Content.ReadFromJsonAsync<List<Application>>();
                }

                return View(apps);
            }            
        }

        // Create form
        public IActionResult Create()
        {
            return View();
        }

        // Save application
        [HttpPost]
        public async Task<IActionResult> Create(Application app)
        {
            var handler = new HttpClientHandler();

            handler.ServerCertificateCustomValidationCallback =
              HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;


            using (HttpClient client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri("https://localhost:44371/");                

                var json = JsonConvert.SerializeObject(app);

                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/Auth/Create", content);

                if (response.IsSuccessStatusCode)
                {
                    //var username = HttpContext.Session.GetString("Username");
                    //app.Username = username;
                    //app.Id = applications.Count + 1;
                    //applications.Add(app);
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Authentication failed. Please try again.");
                    return View(app);
                }
            }

                

        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _applicationService.GetApplication(id);

            if (model != null)
            {
                var app = new Application()
                {
                    Id = model.Id,
                    Name = model.Name,
                    Description = model.Description,
                    Username = model.Username
                };

                return View(app);
            }
            return View();
        }



        [HttpPost]
        // Delete application
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var handler = new HttpClientHandler();

            handler.ServerCertificateCustomValidationCallback =
              HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using (HttpClient client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri("https://localhost:44371/");

                var json = JsonConvert.SerializeObject(id);

                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.DeleteAsync($"api/Auth/Delete/{id}");

                //client.BaseAddress = new Uri("https://localhost:44371/");
                //var response = client.DeleteAsync("api/Auth/Delete", content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }
            return NotFound();
        }       

        public async Task<IActionResult> Details(int id)
        {
            var model = await _applicationService.GetApplication(id);

            if (model != null)
            {
                var app = new Application()
                {
                    Id = model.Id,
                    Name = model.Name,
                    Description = model.Description,
                    Username = model.Username
                };

                return View(app);
            }

            return View();      
        }

        //[HttpPost]
        //public async Task<IActionResult> GenerateKey(Guid appId)
        //{
        //    var key = await _apiKeyService.GenerateKey(appId);

        //    TempData["NewKey"] = key;

        //    return RedirectToAction("Details", new { id = appId });
        //}

        //[HttpPost]
        //public async Task<IActionResult> RevokeKey(Guid keyId, Guid appId)
        //{
        //    await _apiKeyService.RevokeKey(keyId);

        //    return RedirectToAction("Details", new { id = appId });
        //}
    }
}
