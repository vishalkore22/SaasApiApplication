using DotNetCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webApi.Repository;

namespace webApi.Controllers
{

    public class ApiKeyValidationController : BaseController
    {
        private readonly IApikeyRepository _apiKeyRepository;

        public ApiKeyValidationController(IApikeyRepository apiKeyRepository)
        {
            _apiKeyRepository = apiKeyRepository;
        }

        [HttpPost("validate-key")]
        public async Task<IActionResult> ValidateKey([FromBody] ValidateApiKeyRequest request)
        {
            var apiKey = await _apiKeyRepository.GetByKeyAsync(request.ApiKey);

            if (apiKey == null)
            {
                return Ok(new ValidateApiKeyResponse
                {
                    Valid = false,
                    Application = null
                });
            }

            return Ok(new ValidateApiKeyResponse
            {
                Valid = true,
                Application = apiKey.Application.Name
            });
        }
    }
}
