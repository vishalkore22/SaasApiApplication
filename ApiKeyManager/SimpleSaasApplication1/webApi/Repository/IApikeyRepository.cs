using DotNetCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace webApi.Repository
{
    public interface IApikeyRepository
    {
        Task<Apikey> GenerateApiKey(int applicationId);
        Task<List<Apikey>> GetApiKeys(int applicationId);
        Task<Apikey> RevokeApiKey(Guid id);

        Task<Apikey> GetApiKeyAsync(int id);

        Task<List<SelectListItem>> GetApplicationsAsync();

        Task<List<Apikey>> GetApiKeyAsync();

        Task<Apikey> GetByKeyAsync(Guid apiKey);
    }
}
