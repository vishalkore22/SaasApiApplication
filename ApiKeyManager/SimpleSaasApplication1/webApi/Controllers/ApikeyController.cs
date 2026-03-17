using Microsoft.AspNetCore.Mvc;
using webApi.Repository;

namespace webApi.Controllers
{
    public class ApikeyController : BaseController
    {
        private readonly IApikeyRepository _apikeyRepository;

        public ApikeyController(IApikeyRepository apikeyRepository)
        {
            _apikeyRepository = apikeyRepository;
        }
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var apikey = await _apikeyRepository.GetApiKeyAsync();
            if (apikey != null)
            {
                return Ok(apikey);
            }
            return NotFound();
        }
        [HttpGet]
        public async Task<IActionResult> GetApiKey(int applicationId)
        {
            var apiKeys = await _apikeyRepository.GetApiKeys(applicationId);
            if (apiKeys != null)
            {
                return Ok(apiKeys);
            }
            return NotFound();
        }
        [HttpPost("generate")]
        public async Task<IActionResult> Generate(int applicationId)
        {
            var apiKey = await _apikeyRepository.GenerateApiKey(applicationId);

            if (apiKey != null)
            {
                return Ok(apiKey);
            }
            return BadRequest("Failed to generate API key.");
        }
        [HttpPost("revoke")]
        public async Task<IActionResult> Revoke(Guid id)
        {
            var apiKey = await _apikeyRepository.RevokeApiKey(id);
            if (apiKey != null)
            {
                return Ok(apiKey);
            }
            return NotFound("API key not found.");
        }
    }
}
