using DotNetCore;
using SimpleSaasApplication.Interfaces;

namespace SimpleSaasApplication.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly ApplicationDBContext applicationDBContext;

        public ApplicationService(ApplicationDBContext applicationDBContext)
        {
            this.applicationDBContext = applicationDBContext;
        }

        public async Task<Application> GetApplication(int id)
        {
            var application = applicationDBContext.applications.FirstOrDefault(a=>a.Id==id);

            if (application != null)
            {
                return application;
            }
            return null;

        }
    }
}
