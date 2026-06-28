namespace CleanArchitectureIdentityDemo.Application.Security
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(string userId, string email);
    }
}
