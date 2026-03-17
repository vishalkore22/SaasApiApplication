namespace webApi.Repository
{
    public interface IJwtServices
    {
        string GenerateToken(string username);
    }
}
