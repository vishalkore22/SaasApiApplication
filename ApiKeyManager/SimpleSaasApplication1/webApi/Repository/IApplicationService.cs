using DotNetCore;

namespace webApi.Repository
{
    public interface IApplicationService
    {
        Task<List<Application>> GetApplications();

        Task<int> CreateApplication(Application app);

        Task<int> DeleteApplication(int id);
    }
}
