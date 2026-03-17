using DotNetCore;
using Microsoft.EntityFrameworkCore;
using webApi.Repository;

namespace webApi.Services
{
    public class ApplicationService : IApplicationService
    { 
        private readonly ApplicationDBContext _context;
        public ApplicationService(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<List<Application>> GetApplications()
        {
            return await _context.applications.ToListAsync();
        }

        public async Task<int> CreateApplication(Application app)
        {
            try
            {
                _context.applications.Add(app);
                var application= await _context.SaveChangesAsync();
                return application;
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here as needed
                return 0;
            }
        }

        public async Task<int> DeleteApplication(int id)
        {
            var app = await _context.applications.FirstOrDefaultAsync(x=>x.Id==id);
            if (app != null)
            {
                _context.applications.Remove(app);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }
    }
}
