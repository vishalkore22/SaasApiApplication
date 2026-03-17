using DotNetCore;

namespace SimpleSaasApplication.Interfaces
{
    public interface IApplicationService
    {
        Task<Application> GetApplication(int id);

        
    }
}
