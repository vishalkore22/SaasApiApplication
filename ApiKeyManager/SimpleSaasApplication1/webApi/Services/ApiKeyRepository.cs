using DotNetCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using webApi.Repository;

namespace webApi.Services
{
    public class ApiKeyRepository: IApikeyRepository
    {
        private readonly ApplicationDBContext _context;

        public ApiKeyRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Apikey> GenerateApiKey(int applicationId)
        {
            var apiKey = new Apikey
            {
                //Id = Guid.NewGuid(),
                key = Guid.NewGuid().ToString("N"),
                ApplicationId = applicationId,
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow                
            };
            _context.Apikeys.Add(apiKey);
            await _context.SaveChangesAsync();
            return apiKey;
        }


        public async Task<List<Apikey>> GetApiKeys(int applicationId)
        {
            return await _context.Apikeys
                .Where(k => k.ApplicationId == applicationId)
                .ToListAsync();
        }

        public async Task<Apikey> RevokeApiKey(Guid id)
        {
            var apiKey = await _context.Apikeys.FindAsync(id);
            if (apiKey != null)
            {
                apiKey.IsRevoked = true;
                await _context.SaveChangesAsync();
            }
            return apiKey;
        }

        public async Task<Apikey> GetApiKeyAsync(int id)
        {
            var apiKey = await _context.Apikeys.FirstOrDefaultAsync(x=>x.ApplicationId==id);
            return apiKey;
        }

        public async Task<List<SelectListItem>> GetApplicationsAsync()
        {
            var applications = await _context.applications.ToListAsync();
            var selectList = applications.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = a.Description
            }).ToList();
            return selectList;
        }

        public async Task<List<Apikey>> GetApiKeyAsync()
        {
            var apikey = await _context.Apikeys.ToListAsync();
            return apikey;
        }      

        public async Task<Apikey> GetByKeyAsync(Guid apiKey)
        {
            //return await _context.Apikeys
            //    .Include(a => a.Application)
            //    .FirstOrDefaultAsync(a =>a.key == apiKey && !a.IsRevoked);
            return null;

        }
    }
}
