using DotNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webApi.Repository;

namespace SimpleSaasApplication.Controllers
{
    public class ApikeysController : Controller
    {
        private readonly HttpClient _client;
        private readonly IApikeyRepository _apikeyRepository;

        public ApikeysController(HttpClient client, IApikeyRepository apikeyRepository)
        {
            _client = client;
            _apikeyRepository = apikeyRepository;
        }

        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            List<Apikey> apikeys = new List<Apikey>();
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true;

            using (HttpClient client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri("https://localhost:44371/");

                var json = JsonConvert.SerializeObject(client);

                //var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.GetAsync($"api/Apikey/Index");

                if (response.IsSuccessStatusCode)
                {
                    apikeys = await response.Content.ReadFromJsonAsync<List<Apikey>>();

                }
                //return RedirectToAction("Index");
                return View(apikeys);
            }
        }
        [HttpGet]
        // GET: Apikeys
        public async Task<IActionResult> GetApiKey(int id)
        {
            List<Apikey> apikeys = new List<Apikey>();
            var handler= new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true;

            using (HttpClient client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri("https://localhost:44371/");

                var json = JsonConvert.SerializeObject(client);

                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"api/Apikey/Appliocation/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    apikeys= await response.Content.ReadFromJsonAsync<List<Apikey>>();
                    
                }
                //return RedirectToAction("Index");
                return View(apikeys);
            }
            //return RedirectToAction("Index");
        }

        // GET: Apikeys/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            

            return View();
        }
        [HttpGet("Create")]
        // GET: Apikeys/Create
        public async Task<IActionResult> Create()
        {
            var application= await _apikeyRepository.GetApplicationsAsync();
            ViewData["ApplicationId"] = new SelectList(application, "Id", "Description");
            var model = new Apikey()
            {
                Id = Guid.NewGuid(),
                key = "1",
                ApplicationId=1,
                CreatedAt=DateTime.Now
            };
            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,key,ApplicationId,IsRevoked,CreatedAt")] Apikey apikey)
        {
            if (!ModelState.IsValid)
                return View(apikey);
            var handler = new HttpClientHandler();

            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using (HttpClient client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri("https://localhost:44371/");

                var json = JsonConvert.SerializeObject(apikey);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"api/Apikey/Generate/applicationId/{apikey.Id}", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Registration failed");
                }
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var apikey= await _apikeyRepository.GetApiKeyAsync(id);

            if (apikey != null)
            {
                var model= new Apikey
                {
                    Id = apikey.Id,
                    key = apikey.key,
                    ApplicationId = apikey.ApplicationId,
                    IsRevoked = apikey.IsRevoked,
                    CreatedAt = apikey.CreatedAt
                };
                return View(model);
            }
            return View();
        }

        // POST: Apikeys/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var handler = new HttpClientHandler();

            handler.ServerCertificateCustomValidationCallback =
              HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using (HttpClient client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri("https://localhost:44371/");

                var json = JsonConvert.SerializeObject(id);

                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.DeleteAsync($"api/Apikey/Delete/{id}");
                
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }
            return NotFound();
            
        }

        //private bool ApikeyExists(Guid id)
        //{
        //return _context.Apikeys.Any(e => e.Id == id);
        //}

        public async Task<IActionResult> Validate()
        {
            var model = new ValidateApiKeyRequest
            {
                ApiKey =Guid.NewGuid()
            };
            return View(model);
        }
    }
}
